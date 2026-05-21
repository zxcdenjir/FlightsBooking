using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class AirportDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заполните код!")]
    public string Code { get; set; } = null!;

    [Required(ErrorMessage = "Заполните название!")]
    public string Name { get; set; } = null!;

    public int CountryId { get; set; }

    public int CityId { get; set; }

    [Required(ErrorMessage = "Выберите страну!")]
    public CountryDto? Country { get; set; }

    [Required(ErrorMessage = "Выберите город!")]
    public CityDto? City { get; set; }
    
    public override string ToString() => Name;
}