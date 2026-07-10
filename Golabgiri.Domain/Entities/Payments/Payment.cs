using Golabgiri.Domain.Entities.Transactions;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Payments;

public class Payment:BaseEntityId
{
    public long TransactionId { get;private set; }
    public DateTimeOffset DateTime { get;private set; }
    public decimal Amount { get;private set; }

    #region Relations

    public Transaction Transaction { get; private set; } = null!;

    #endregion

    #region Constructors

    private Payment()
    {
        
    }
    public Payment(long id,long transactionId, decimal amount)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(transactionId);
        Guard.AgainstNegativeAmount(amount);
        Id = id;
        TransactionId = transactionId;
        DateTime = DateTime.UtcDateTime;
        Amount = amount;
    }

    #endregion

    #region Functions

    public void IncreaseAmount(decimal amount)
    {
        Guard.AgainstNegativeAmount(amount);
        Amount += amount;
    }

    public void DecreaseAmount(decimal amount)
    {
        Guard.AgainstNegativeAmount(amount);
        Amount -= amount;
    }    

    #endregion
    
}