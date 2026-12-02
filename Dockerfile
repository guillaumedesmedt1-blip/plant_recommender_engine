# Stage 1: 
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY plant_recommender_engine.csproj ./
RUN dotnet restore

COPY . .

RUN dotnet publish -c Release -o /app/publish



# TWEEDE FASE: applicatie runnen
#hier gebruiken we een lichtere image met alleen de ASP.NET Core runtime (maar niet alle ontwikkeltools))
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app
#kopieëren van gepubliceerde resultaat van eerste buildfase
COPY --from=build /app/publish .
#hiermee zorgen we dat container bedoelt is om verkeer op te vangen op poort 8080
EXPOSE 8080
#Welk adres en welke poort die moet luisteren 
ENV ASPNETCORE_URLS=http://+:8080
#dit geeft aan de runtime de opdracht om plant_recommender ... .ddl uit te voeren
ENTRYPOINT ["dotnet", "plant_recommender_engine.dll"]