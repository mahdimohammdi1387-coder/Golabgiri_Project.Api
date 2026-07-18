using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Customers;
using Golabgiri.Domain.Entities.Payments;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Transactions;

public class Transaction: BaseEntityId
{
    private readonly List<ActivitiesItem> _activitiesItems = [];
    private readonly List<Payment> _payments = [];
    
    public long CustomerId { get;private set; }
    public TransactionType TransactionType { get;private set; }
    public DateTimeOffset DateTime { get; private set; }
    public string? Description { get;private set; }
    public TransactionStatus TransactionStatus { get;private set; }

    #region Relations
    
    public IReadOnlyCollection<ActivitiesItem> ActivitiesItem => _activitiesItems.AsReadOnly();
    public IReadOnlyCollection<Payment> Payment => _payments.AsReadOnly();
    #endregion

    #region Constructors

    private Transaction()
    {
        
    }

    public Transaction(long id,long customerId,TransactionType transactionType,string? description)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(customerId);
        Id = id;
        CustomerId = customerId;
        TransactionType = transactionType;
        DateTime = DateTime.UtcDateTime;
        Description = description;
    }

    #endregion

    #region Functions

    public void AddItem(Product product)
    {
        var item=new ActivitiesItem(_activitiesItems.Count+1,Id,ActivityItem.Transaction,product.Id,product.Value,
            product.UnitPrice,product.ProductUnitId);
        _activitiesItems.Add(item);
    }

    public void AddPayment(decimal amount)
    {
        var payment=new Payment(_payments.Count+1,Id,amount); 
        _payments.Add(payment);
        TransactionStatus=TransactionStatus.Pending;
    }
    
    #endregion
}