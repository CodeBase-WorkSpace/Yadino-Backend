using System.Diagnostics;
using System.Reflection;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using Yadino.Api.Extensions;
using Yadino.Application;
using Yadino.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();

var app = builder.Build();

app.UsePresentation();

app.Run();