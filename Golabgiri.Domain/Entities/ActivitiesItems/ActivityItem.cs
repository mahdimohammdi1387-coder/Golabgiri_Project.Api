using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Transactions;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.ActivitiesItems;

public class ActivitiesItem:BaseEntityId
{
    public ActivityItem ActivityItem { get;private set; }
    public long ActivityId { get;private set; }
    public long ProductId { get;private set; }
    public decimal Value { get;private set; }
    public long ProductUnitId { get;private set; }
    public decimal UnitPrice { get;private set; }

    #region Constractors

    private ActivitiesItem()
    {
            
    }

    public ActivitiesItem(long id,long activityId, ActivityItem activityItem, long productId, decimal value, decimal unitPrice,long productUnitId)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(productId);
        Guard.AgainstNegativeAmount(unitPrice);
        Guard.AgainstNegativeValue(value);
        Guard.AgainstInvalidId(productUnitId);
        Guard.AgainstInvalidId(activityId);
        Id = id;
        ActivityItem = activityItem;
        ProductId = productId;
        Value = value;
        UnitPrice = unitPrice;
        ProductUnitId = productUnitId;
        ActivityId = activityId;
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
    

    #endregion
}