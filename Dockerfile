#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["UI/Orbita.API/Orbita.API.csproj", "UI/Orbita.API/"]
COPY ["Application/Orbita.Application/Orbita.Application.csproj", "Application/Orbita.Application/"]
COPY ["Domain/Orbita.Domain.Core/Orbita.Domain.Core.csproj", "Domain/Orbita.Domain.Core/"]
COPY ["Domain/Orbita.Domain/Orbita.Domain.csproj", "Domain/Orbita.Domain/"]
COPY ["Infrastructure/Orbita.Infrastruture.Notification/Orbita.Infrastruture.Notification.csproj", "Infrastructure/Orbita.Infrastruture.Notification/"]
COPY ["Infrastructure/Orbita.Infrastructure.Helper/Orbita.Infrastructure.Helper.csproj", "Infrastructure/Orbita.Infrastructure.Helper/"]
COPY ["PDF/Orbita.PDF/Orbita.PDF.csproj", "PDF/Orbita.PDF/"]
COPY ["AWS/Orbita.AWS.S3.Bucket/Orbita.AWS.S3.Bucket.csproj", "AWS/Orbita.AWS.S3.Bucket/"]
COPY ["Infrastructure/Orbita.Infrastruture/Orbita.Infrastruture.csproj", "Infrastructure/Orbita.Infrastruture/"]
COPY ["Domain/Orbita.Domain.Services/Orbita.Domain.Services.csproj", "Domain/Orbita.Domain.Services/"]
RUN dotnet restore "UI/Orbita.API/Orbita.API.csproj"
COPY . .
WORKDIR "/src/UI/Orbita.API"
RUN dotnet build "Orbita.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Orbita.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Orbita.API.dll"]