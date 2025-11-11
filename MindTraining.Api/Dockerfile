FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["MindTraining.Api/MindTraining.Api.csproj", "MindTraining.Api/"]
COPY ["MindTraining.Application/MindTraining.Application.csproj", "MindTraining.Application/"]
COPY ["MindTraining.Domain/MindTraining.Domain.csproj", "MindTraining.Domain/"]
COPY ["MindTraining.Infrastructure/MindTraining.Infrastructure.csproj", "MindTraining.Infrastructure/"]
RUN dotnet restore "MindTraining.Api/MindTraining.Api.csproj"
COPY . .
WORKDIR "/src/MindTraining.Api"
RUN dotnet build "MindTraining.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MindTraining.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MindTraining.Api.dll"]

