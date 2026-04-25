using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NightDrive.Core;
using NightDrive.Core.Device.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCore();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/packet", ([FromBody]ICollection<PacketModel> packets) =>
{
   Console.WriteLine($"Received {packets.Count} packets"); 
}).WithName("SavePackets");

app.Run();
