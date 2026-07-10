using Golabgiri.Domain.Constants;
using Golabgiri.Domain.Exceptions;

namespace Golabgiri.Domain.SharedKernels.BaseValids;

public static class Guard
{
    public static void AgainstNegativeValue(decimal value)
    {
        if (value < 0)
            throw new InvalidValueException();
    }
    
    public static void AgainstNegativeAmount(decimal amount)
    {
        if (amount < 0)
         throw new InValidAmountException();
    }

    public static void AgainstNullOrEmpty(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new NullOrEmptyException();
    }

    public static void AgainstInvalidId(long id)
    {
        if (id <= 0)
            throw new ValidException();
    }
    
}