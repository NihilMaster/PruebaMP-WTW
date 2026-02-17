using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    public class CreateOrderItemDto
    {
        [Required(ErrorMessage = "El ProductId es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El ProductId debe ser mayor a 0")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Quantity { get; set; }
    }
}
