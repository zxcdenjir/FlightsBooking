using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class TicketDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int FlightId { get; set; }

    [Required(ErrorMessage = "Заполните номер места!")]
    public int SeatNumber { get; set; }

    [Required(ErrorMessage = "Выберите дату бронирования!")]
    public DateTime BookingDate { get; set; }

    [Required(ErrorMessage = "Выберите полёт!")]
    public FlightDto? Flight { get; set; }
    
    public override string ToString() => 
        $"{Flight.FromAirport} -> {Flight.ToAirport} ({Flight.FlightNumber}). Место - {SeatNumber} | {Flight.DepartureTime:g}";
}