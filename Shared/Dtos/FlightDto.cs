using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class FlightDto
{
    public int Id { get; set; }

    public int AircraftId { get; set; }

    public int FromAirportId { get; set; }

    public int ToAirportId { get; set; }

    [Required(ErrorMessage = "Заполните время отправления!")]
    public DateTime DepartureTime { get; set; }

    [Required(ErrorMessage = "Заполните время прибытия!")]
    public DateTime ArrivalTime { get; set; }

    [Required(ErrorMessage = "Заполните номер полёта!")]
    public string FlightNumber { get; set; } = null!;

    [Required(ErrorMessage = "Заполните стоимость полёта!")]
    public decimal BasePrice { get; set; }

    public TimeSpan OnTheWay => ArrivalTime - DepartureTime;

    [Required(ErrorMessage = "Выберите самолёт!")]
    public AircraftDto? Aircraft { get; set; }

    [Required(ErrorMessage = "Заполните аэропорт отправления!")]
    public AirportDto? FromAirport { get; set; }

    [Required(ErrorMessage = "Заполните аэропорт прибытия!")]
    public AirportDto? ToAirport { get; set; }
    
    public override string ToString() => $"{FromAirport} -> {ToAirport} ({FlightNumber})";
}