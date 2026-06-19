# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ExamProj.sln .
COPY ExamProj.Domain/ExamProj.Domain.csproj ExamProj.Domain/
COPY ExamProj.Application/ExamProj.Application.csproj ExamProj.Application/
COPY ExamProj.Infrastructure/ExamProj.Infrastructure.csproj ExamProj.Infrastructure/
COPY ExamProj.Web/ExamProj.Web.csproj ExamProj.Web/
RUN dotnet restore

COPY . .
RUN dotnet publish ExamProj.Web/ExamProj.Web.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "ExamProj.Web.dll"]
