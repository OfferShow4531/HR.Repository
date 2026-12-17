# См. статью по ссылке https://aka.ms/customizecontainer, чтобы узнать как настроить контейнер отладки и как Visual Studio использует этот Dockerfile для создания образов для ускорения отладки.

# Этот этап используется при запуске из VS в быстром режиме (по умолчанию для конфигурации отладки)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["HR.LeaveManagement.Api/HR.LeaveManagement.Api.csproj", "HR.LeaveManagement.Api/"]
COPY ["HR.LeaveManagement.Application/HR.LeaveManagement.Application.csproj", "HR.LeaveManagement.Application/"]
COPY ["HR.LeaveManagement.Domain/HR.LeaveManagement.Domain.csproj", "HR.LeaveManagement.Domain/"]
COPY ["HR.LeaveManagement.Identity/HR.LeaveManagement.Identity.csproj", "HR.LeaveManagement.Identity/"]
COPY ["HR.LeaveManagement.Infrastructure/HR.LeaveManagement.Infrastructure.csproj", "HR.LeaveManagement.Infrastructure/"]
COPY ["HR.LeaveManagement.Persistence/HR.LeaveManagement.Persistence.csproj", "HR.LeaveManagement.Persistence/"]
RUN dotnet restore "./HR.LeaveManagement.Api/HR.LeaveManagement.Api.csproj"
COPY . .
WORKDIR "/src/HR.LeaveManagement.Api"
RUN dotnet build "./HR.LeaveManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HR.LeaveManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HR.LeaveManagement.Api.dll"]