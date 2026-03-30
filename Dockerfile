FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY klottr.csproj .
RUN dotnet restore klottr.csproj

COPY . .
RUN dotnet build klottr.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish klottr.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app
COPY --from=publish /app/publish .

USER 1000:1000
EXPOSE 8080

ENTRYPOINT ["dotnet", "klottr.dll"]
