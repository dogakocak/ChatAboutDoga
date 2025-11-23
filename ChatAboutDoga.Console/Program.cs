using ChatAboutDoga.ConsoleApp;
using ChatAboutDoga.ConsoleApp.Infrastructure;
using ChatAboutDoga.Core.Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<IAiClient, GeminiClient>();
builder.Services.AddTransient<IApiProvider, ApiProvider>();
builder.Services.AddTransient<IPromptProvider, PromptProvider>();


builder.Services.AddHostedService<MainWorker>();

var app = builder.Build();

app.Run();

