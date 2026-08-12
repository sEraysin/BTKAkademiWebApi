using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public record BookDto
    {
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }

    public record BookDtoForInsertion : BookDtoForManipulation
    {
        [Required(ErrorMessage = "Zorunlu yaz")]
        public int CategoryId { get; init; }
    }

    public record BookDtoForUpdate : BookDtoForManipulation
    {
        [Required(ErrorMessage = "Zorunlu yaz")]
        public int CategoryId { get; init; }
    }
}