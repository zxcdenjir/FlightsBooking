namespace Shared.Dtos;

public class UserRoleDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public override string ToString() => Name;
}