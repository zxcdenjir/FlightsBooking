using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class AircraftDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заполните название модели!")]
    public string Model { get; set; } = null!;

    [Required(ErrorMessage = "Заполните производителя!")]
    public string Manufacturer { get; set; } = null!;

    [Required(ErrorMessage = "Заполните количество мест!")]
    public int SeatsCount { get; set; }
    
    public override string ToString() => $"{Manufacturer} {Model}";
}
