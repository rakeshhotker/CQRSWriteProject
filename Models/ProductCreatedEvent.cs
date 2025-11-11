namespace CQRS.Models
{
    public record ProductCreateEvent(string Name, decimal Price, Guid ProductId);

    public record ProductUpdateEvent(string Name,decimal Price, Guid ProductId);

}