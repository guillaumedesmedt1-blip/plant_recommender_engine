using System;

using PlantRecommender.Services;
using PlantRecommender.Agents;

var builder = WebApplication.CreateBuilder(args);//voor config voor starten v.d. app

builder.Services.AddControllers();//we gebruiken controllers
builder.Services.AddSingleton<RecommenderService>();//dependency injection -> checken (singleton zorgt dat zelfde blijft gebruiken zolang app draait)
builder.Services.AddSingleton<FloraPlantService>();//hierdoor wordt slechts één instantie van floraplantservice per applicatie aangemaakt en hoeven we niet bij iedere aanvraag het csv bestand opnieuw uit te lezen.
//ook andere mogelijkheden dan singleton bv addtransient om bij elke http request te doen maar niet nodig hier omdat de database toch niet verandert
builder.Services.AddSingleton<PersonalizedRecommenderService>();

builder.Services.AddTransient<PlantAgent>();
var app = builder.Build();//effectief builden wat je geconfiged hebt hiervoor


app.UseDefaultFiles();//Zorgt ervoor dat index.html als standaardpagina geselecteerd wordt.
app.UseStaticFiles();//Maakt bestanden uit wwwroot beschikbaar via HTTP.

app.MapControllers();//maakt endpoints effectief beschikbaar

//app.MapGet("/", () => "Plant Recommender API is running!");

app.Run();//webserver starten -> dan http://localhost:5281/api/recommendations/easy

