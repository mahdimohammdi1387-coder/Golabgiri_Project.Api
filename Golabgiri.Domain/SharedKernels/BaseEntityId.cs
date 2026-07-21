namespace Golabgiri.Domain.SharedKernels;

public class BaseEntityId
{
    public long Id { get;protected set; }
    public bool IsDelete { get; set; }
}