using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class CityDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заполните название!")]
    public string Name { get; set; } = null!;

    public override string ToString() => Name;
}