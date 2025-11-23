# Use the .NET SDK to build your project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the solution and project files
COPY SendMailAPI.sln ./
COPY SendMailAPI/SendMailAPI.csproj SendMailAPI/

# Restore dependencies
RUN dotnet restore SendMailAPI.sln

# Copy the entire project code
COPY SendMailAPI/. ./SendMailAPI

# Publish the project (release configuration)
WORKDIR /src/SendMailAPI
RUN dotnet publish -c Release -o /app/publish --no-restore

# Build the runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

# Let ASP.NET Core listen on the assigned port (provided via env)
ENV ASPNETCORE_URLS=http://+:$PORT  
EXPOSE $PORT

ENTRYPOINT ["dotnet", "SendMailAPI.dll"]
