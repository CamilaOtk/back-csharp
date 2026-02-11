using Autofac;
using Example.Application;
using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper;
using Example.Application.Mapper;
using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Services;
using Example.Infrastruture.Data.Repositories;

namespace Example.Infrastruture.CrossCutting.IOC
{
    internal class ConfigurationIOC
    {
        public static void Load(ContainerBuilder builder)
        {
            #region IOC

            #region Application
            builder.RegisterType<UserApplication>().As<IUserApplication>();
            builder.RegisterType<HtmlPDFApplication>().As<IHtmlPDFApplication>();
            builder.RegisterType<EmailApplication>().As<IEmailApplication>();
            builder.RegisterType<EmailActionApplication>().As<IEmailActionApplication>();

            #endregion Application

            #region Service
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<HtmlPDFService>().As<IHtmlPDFService>();
            builder.RegisterType<EmailService>().As<IEmailService>();
            builder.RegisterType<EmailActionService>().As<IEmailActionService>();
            #endregion Service

            #region Repository
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<HtmlPDFRepository>().As<IHtmlPDFRepository>();
            builder.RegisterType<EmailRepository>().As<IEmailRepository>();
            builder.RegisterType<EmailActionRepository>().As<IEmailActionRepository>();

            #endregion Repository

            #region Mapper
            builder.RegisterType<UserMapper>().As<IUserMapper>();
            builder.RegisterType<HtmlPDFMapper>().As<IHtmlPDFMapper>();
            builder.RegisterType<EmailMapper>().As<IEmailMapper>();
            builder.RegisterType<EmailActionMapper>().As<IEmailActionMapper>();
            #endregion Mapper

            #endregion IOC
        }
    }
}