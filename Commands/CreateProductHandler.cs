using System.Text.Json;
using CQRS.Data;
using CQRS.Entities;
using CQRS.Models;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Commands
{
    public class CreateProductHandler
    {
        private readonly WriteDbContext _write;

        public CreateProductHandler(WriteDbContext write)
        {
            _write = write;
        }

        public async Task<Guid> Handle(CreateProductCommand cmd)
        {
            using var tx = await _write.Database.BeginTransactionAsync();
            Guid res;
            var existingProd = await _write.Products.FirstOrDefaultAsync(x => x.Id == cmd.Id);
            if (existingProd is not null)
            {
                existingProd.Name = cmd.Name;
                existingProd.Price = cmd.Price;
                existingProd.UpdatedAt = DateTime.UtcNow;
                var evt = new ProductUpdateEvent(existingProd.Name, existingProd.Price,existingProd.Id);
                var outbox = new OutBoxMessage
                {
                    Id=Guid.NewGuid(),
                    Type = nameof(ProductUpdateEvent),
                    Payload = JsonSerializer.Serialize(evt),
                    CreatedAt = DateTime.UtcNow
                };
                res = existingProd.Id;
                _write.OutBoxMessages.Add(outbox);
            }
            else
            {
                var product = new Entities.Product();
                product.Id = new Guid();
                product.Name = cmd.Name;
                product.CreatedAt = DateTime.UtcNow;
                product.Price = cmd.Price;
                _write.Products.Add(product);
                var evt = new ProductCreateEvent(product.Name, product.Price,product.Id);

                var outbox = new OutBoxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = nameof(ProductCreateEvent),
                    Payload = JsonSerializer.Serialize(evt),
                    CreatedAt = DateTime.UtcNow
                };
                res = product.Id;
                _write.OutBoxMessages.Add(outbox);
            }

            await _write.SaveChangesAsync();
            await tx.CommitAsync();

            return res;
        }
    }

}