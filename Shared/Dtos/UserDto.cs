using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos;

public class UserDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Заполните имя!")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Заполните фамилию!")]
    public string SecondName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    [Required(ErrorMessage = "Заполните номер телефона!")]
    [Phone(ErrorMessage = "Неверный формат телефона!")]
    public string PhoneNumber { get; set; } = null!;

    [Required(ErrorMessage = "Заполните паспортные данные!")]
    public string PassportData { get; set; } = null!;

    [Required(ErrorMessage = "Выберите дату рождения!")]
    public DateOnly DateOfBirth { get; set; }

    public int RoleId { get; set; }

    [Required(ErrorMessage = "Заполните почту!")]
    [EmailAddress(ErrorMessage = "Неверный формат почты!")]
    public string Email { get; set; } = null!;
    
    [Required(ErrorMessage = "Заполните пароль!")]
    [MinLength(8, ErrorMessage = "Пароль должен быть не менее 8 символов!")]
    public string Password { get; set; } = null!;

    public UserRoleDto? Role { get; set; }

    public List<TicketDto> Tickets { get; set; } = [];
    
    public override string ToString() =>  $"{SecondName} {FirstName} {MiddleName}";
}