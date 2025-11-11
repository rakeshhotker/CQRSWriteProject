using System.Text.Json;
using Azure.Messaging.ServiceBus;
using CQRS.Data;
using CQRS.Entities;
using CQRS.Models;
using Microsoft.EntityFrameworkCore;

namespace CQRS.HostedServices
{
    public class OutboxProcessor: BackgroundService
    {
        private readonly IServiceProvider _provider;
        private readonly ServiceBusSender _sender;
        public OutboxProcessor(IServiceProvider provider, ServiceBusSender sender)
        {
            _provider = provider;
            _sender = sender;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _provider.CreateScope();
                var writeDb = scope.ServiceProvider.GetRequiredService<WriteDbContext>();
                var readDb = scope.ServiceProvider.GetRequiredService<ReadDbContext>();
                var messages = await writeDb.OutBoxMessages.Where(x => x.ProcessedAt == null).OrderBy(x => x.CreatedAt).Take(10).ToListAsync(stoppingToken);
                foreach (var msg in messages)
                {
                    var sbMsg = new ServiceBusMessage(msg.Payload)
                    {
                        Subject = msg.Type,
                        MessageId = msg.Id.ToString()
                    };
                    await _sender.SendMessageAsync(sbMsg, stoppingToken);
                    msg.ProcessedAt = DateTime.UtcNow;
                }
                await writeDb.SaveChangesAsync(stoppingToken);
                await Task.Delay(1000, stoppingToken);
            }
        }
        
        // private async Task HandleMessage(OutBoxMessage msg, ReadDbContext readDb, CancellationToken ct)
        // {
        //     if (msg.Type == nameof(ProductCreateEvent))
        //     {
        //         var evt = JsonSerializer.Deserialize<ProductCreateEvent>(msg.Payload)!;
        //         var readModel = new Models.Product
        //         {
        //             Id = evt.id,
        //             Name = evt.Name,
        //             Price = evt.Price
        //         };
        //         readDb.Products.Add(readModel);
        //         await readDb.SaveChangesAsync(ct);
        //     }
           
        // }
    }
}