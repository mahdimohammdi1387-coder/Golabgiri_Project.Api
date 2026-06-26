namespace Golabgiri.Api.Models;

public class User
{
    public int Id { get; set; } 
    public string Name { get; set; } = null!;
    public string Family { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
}