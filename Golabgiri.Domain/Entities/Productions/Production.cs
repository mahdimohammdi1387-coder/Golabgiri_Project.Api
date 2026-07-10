using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Productions;

public class Production:BaseEntityId
{
    private readonly List<ActivitiesItem> _activitiesItems=new ();
    
    public long ProductId { get;private set; }
    public DateTimeOffset DateTime { get;private set; }
    public decimal UnitPrice { get;private set; }
    public decimal Value { get;private set; }
    public long UnitId { get;private set; }
    public decimal TotalAmount { get;private set; }
    public string? Description { get;private set; } = null!;

    #region Relations

    public Product Product { get;private set; } = null!;
    public Unit Unit { get;private set; } = null!;
    public  IReadOnlyCollection<ActivitiesItem> ActivitiesItem => _activitiesItems.AsReadOnly();

    #endregion

    #region Constructors

    private Production()
    {
        
    }

    public Production(long id,long productId,decimal unitPrice,decimal value,long unitId,string? description,decimal totalAmount)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(productId);
        Guard.AgainstNegativeAmount(unitPrice);
        Guard.AgainstNegativeValue(value);
        Guard.AgainstNegativeAmount(totalAmount);
        Guard.AgainstInvalidId(unitId);
        Id = id;
        ProductId = productId;
        DateTime = DateTime.UtcDateTime;
        UnitPrice = unitPrice;
        Value = value;
        UnitId = unitId;
        TotalAmount = totalAmount;
        Description=description;
    }
    #endregion

    #region Functions

    public void IncreaseValue(decimal value)
    {
        Guard.AgainstNegativeValue(value);
        Value += value;
    }
    public void DecreaseValue(decimal value)
    {
        Guard.AgainstNegativeValue(value);
        Value -= value;
    }
    public void IncreaseUnitPrice(decimal unitPrice)
    {
        Guard.AgainstNegativeAmount(unitPrice);
        UnitPrice += unitPrice;
    }

    public void DecreaseUnitPrice(decimal unitPrice)
    {
        Guard.AgainstNegativeAmount(unitPrice);
        UnitPrice -= unitPrice;
    }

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