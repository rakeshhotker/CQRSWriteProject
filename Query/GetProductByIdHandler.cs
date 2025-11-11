using CQRS.Data;
using CQRS.Models;
using Microsoft.EntityFrameworkCore;

namespace CQRS.Query
{
    public class GetProductByIdHandler
    {
        private readonly ReadDbContext _read;

        public GetProductByIdHandler(ReadDbContext read)
        {
            _read = read;
        }

        public async Task<Product?> Handle(Guid id)
        {
            return await _read.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}