using Azure.Messaging.ServiceBus;
using CQRS.Commands;
using CQRS.Data;
using CQRS.HostedServices;
using CQRS.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<WriteDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("WriteDb")));

builder.Services.AddDbContext<ReadDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("ReadDb")));
builder.Services.AddSingleton<ServiceBusClient>(sp =>
{
    var cs = builder.Configuration["ServiceBus:ConnectionString"];
    return new ServiceBusClient(cs);
});
builder.Services.AddSingleton<ServiceBusSender>(sp =>
{
    var client = sp.GetRequiredService<ServiceBusClient>();
    var topic = builder.Configuration["ServiceBus:TopicName"];
    return client.CreateSender(topic);
});
builder.Services.AddHostedService<OutboxProcessor>();

builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<GetProductByIdHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.UseHttpsRedirection();
app.MapControllers();



app.Run();
