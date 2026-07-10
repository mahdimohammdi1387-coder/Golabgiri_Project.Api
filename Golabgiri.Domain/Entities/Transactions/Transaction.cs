using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Domain.Entities.Payments;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Transactions;

public class Transaction: BaseEntityId
{
    private readonly List<ActivitiesItem> _activitiesItems = new();
    private readonly List<Payment> _payments = new();
    
    public long CustomerId { get;private set; }
    public TransactionType TransactionType { get;private set; }
    public DateTimeOffset DateTime { get; private set; }
    public decimal TotalAmount { get;private set; }
    public string? Description { get;private set; }

    #region Relations

    public Customer Customer { get;private set; } = null!;
    public IReadOnlyCollection<ActivitiesItem> ActivitiesItem => _activitiesItems.AsReadOnly();
    public IReadOnlyCollection<Payment> Payment => _payments.AsReadOnly();
    #endregion

    #region Constructors

    private Transaction()
    {
        
    }

    public Transaction(long id,long customerId,TransactionType transactionType,decimal totalAmount,string? description)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(customerId);
        Guard.AgainstNegativeAmount(totalAmount);
        Id = id;
        CustomerId = customerId;
        TransactionType = transactionType;
        DateTime = DateTime.UtcDateTime;
        TotalAmount = totalAmount;
        Description = description;
    }

    #endregion

    #region Functions
    
    public void IncreaseTotalAmount(decimal totalAmount)
    {
        Guard.AgainstNegativeAmount(totalAmount);
        TotalAmount += totalAmount;
    }

    public void DecreaseTotalAmount(decimal totalAmount)
    {
        Guard.AgainstNegativeAmount(totalAmount);
        TotalAmount -= totalAmount;
    }

    #endregion
}