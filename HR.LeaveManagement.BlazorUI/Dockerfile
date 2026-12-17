FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "HR.LeaveManagement.BlazorUI/HR.LeaveManagement.BlazorUI.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY HR.LeaveManagement.BlazorUI/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80