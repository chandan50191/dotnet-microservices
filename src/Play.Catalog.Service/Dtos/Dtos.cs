using System.ComponentModel.DataAnnotations;

namespace Play.Catalog.Service.Dtos
{
    public record ItemDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
        public DateTimeOffset CreatedDate { get; init; }
    }

    public record CreateItemDto
    {
        public required string Name { get; init; }
        public string Description { get; init; }
        [Range(0, 100)]
        public decimal Price { get; init; }
    }

    public record UpdateItemDto
    {
        public required string Name { get; init; }
        public string Description { get; init; }
        [Range(0, 100)]
        public decimal Price { get; init; }
    }

}
