using Autofac;
using Example.API.Extensions;
using Example.API.Middlewares.Log;
using Example.Domain.Core.Attributes;
using Example.Domain.Entities.AWS;
using Example.Infrastructure.Helper.Email;
using Example.Infrastructure.Helper.Email.Models;
using Example.Infrastructure.Helper.Interfaces.Helper;
using Example.Infrastruture.CrossCutting.IOC;
using Example.Infrastruture.Data.Repositories.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace Example.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHealthChecks();
            services.AddCors();

            var connection = Configuration["ConnectionStrings:SqlConnectionString"];
            services.AddSingleton<IConnectionFactory>(provider => new SqlConnectionFactory(connection));
            services.AddControllers();

            services.Configure<FormOptions>(options =>
            {
                // Set the limit to 128 MB
                options.MultipartBodyLengthLimit = 134217728;
            });

            services.AddRazorPages(options =>
            {
                options.Conventions
                    .AddPageApplicationModelConvention("/FileUploadPage",
                        model =>
                        {
                            // Handle requests up to 50 MB
                            model.Filters.Add(
                                new RequestSizeLimitAttribute(134217728));
                        });
            });

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1", Description = "By Devs do momento" });
                c.SchemaFilter<SwaggerIgnoreFilter>();
                c.MapType<TimeSpan>(() => new OpenApiSchema
                {
                    Type = "string",
                    Example = new OpenApiString("00:00:00")
                });


                foreach (var filePath in Directory.GetFiles(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty), "*.xml"))
                {
                    try
                    {
                        c.IncludeXmlComments(filePath);
                    }
                    catch (Exception)
                    {
                        //Ignore xml;
                    }
                }

                // Include 'SecurityScheme' to use JWT Authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                           {
                             new OpenApiSecurityScheme
                             {
                               Reference = new OpenApiReference
                               {
                                 Type = ReferenceType.SecurityScheme,
                                 Id = "Bearer"
                               }
                              },
                              new string[] { }
                            }
                });
            });

            services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(cfg =>
            {
                cfg.RequireHttpsMetadata = false;
                cfg.SaveToken = true;
                cfg.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Configuration["Secret:Key"])),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            var AccessKey = Configuration["Secret:AWS:AwsCredentials:AccessKey"];
            var SecretKey = Configuration["Secret:AWS:AwsCredentials:SecretKey"];
            var Name = Configuration["Secret:AWS:LogGroup:Name"];
            var Region = Configuration["Secret:AWS:LogGroup:Region"];
            var Bucketname = Configuration["Secret:AWS:Bucket:Name"];
            var Bucketregion = Configuration["Secret:AWS:Bucket:Region"];

            Credential CredentialsGmail = new Credential()
            {
                EmailFrom = Configuration["Credentials:Gmail:email"],
                Password = Configuration["Credentials:Gmail:password"],
                EnableSSL = true,
                PortNumber = 587,
                SmtpAddress = "smtp.gmail.com",
            };

            //var layouts = Configuration["Layouts"];

            services.AddSingleton<IEmailHelper>(
                new EmailHelper(CredentialsGmail, AccessKey, SecretKey)
                );

            services.AddTransient<ILogger>(x => new Logger(new AppSettings()
            {
                AwsSettings = new AwsSettings()
                {
                    AccessId = AccessKey,
                    AccessKey = SecretKey,
                    CloudWatchLogGroup = Name,
                    Region = Region
                }
            }));

            services.AddCredentialsAws(new Settings()
            {
                aws = new Settings.AWS
                {
                    awsCredentials = new Settings.AWS.AwsCredentials()
                    {
                        accessKey = AccessKey,
                        secretKey = SecretKey
                    },
                    bucket = new Settings.AWS.S3Bucket()
                    {
                        bucketname = Bucketname,
                        bucketregion = Bucketregion
                    }
                }
            });
        }

        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new ModuleIOC());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseHealthChecks("/");

            app.UseRequestLog();


            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger(options =>
            {
                options.SerializeAsV2 = true;
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API");
            });

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors(x => x
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());


            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}