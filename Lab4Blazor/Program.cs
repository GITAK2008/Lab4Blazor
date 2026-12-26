using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Lab4Blazor;
using Lab4Blazor.DataAccess;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Адрес GraphQL API задаётся в wwwroot/appsettings.json (секция Api:GraphQlUrl).
var graphQlUrl = builder.Configuration["Api:GraphQlUrl"] ?? "https://localhost:7121/graphgl/";

builder.Services.AddSingleton(_ => new GraphQLHttpClient(
    new GraphQLHttpClientOptions
    {
        EndPoint = new Uri(graphQlUrl)
    },
    new NewtonsoftJsonSerializer()));

builder.Services.AddScoped<Query>();
builder.Services.AddScoped<Mutation>();

await builder.Build().RunAsync();
