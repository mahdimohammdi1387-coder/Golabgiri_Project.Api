namespace Golabgiri.Domain.SharedKernels;

public class BaseEntity:BaseEntityId
{
    public string Name { get; protected set; } = null!;
}