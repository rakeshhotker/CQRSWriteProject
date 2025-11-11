namespace CQRS.Models
{
public record CreateProductCommand(Guid? Id,string Name,decimal Price);
    
}