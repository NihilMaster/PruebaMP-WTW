using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "El nombre del cliente es requerido")]
        [StringLength(120, ErrorMessage = "El nombre no puede exceder 120 caracteres")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere al menos un item")]
        [MinLength(1, ErrorMessage = "El pedido debe tener al menos un item")]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
