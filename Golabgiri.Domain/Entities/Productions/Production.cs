using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Productions;

public class Production:BaseEntityId
{
    private readonly List<ActivitiesItem> _activitiesItems=[];
    
    public long ProductId { get;private set; }
    public DateTimeOffset DateTime { get;private set; }
    public decimal UnitPrice { get;private set; }
    public decimal Value { get;private set; }
    public long UnitId { get;private set; }
    public string? Description { get;private set; } = null!;

    #region Relations

    public  IReadOnlyCollection<ActivitiesItem> ActivitiesItem => _activitiesItems.AsReadOnly();

    #endregion

    #region Constructors

    private Production()
    {
        
    }

    public Production(long id,long productId,decimal unitPrice,decimal value,long unitId,string? description)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstInvalidId(productId);
        Guard.AgainstNegativeAmount(unitPrice);
        Guard.AgainstNegativeValue(value);
        Guard.AgainstInvalidId(unitId);
        Id = id;
        ProductId = productId;
        DateTime = DateTime.UtcDateTime;
        UnitPrice = unitPrice;
        Value = value;
        UnitId = unitId;
        Description=description;
    }
    #endregion

    #region Functions

    public void AddItem(Product product)
    {
        var item=new ActivitiesItem(_activitiesItems.Count+1,Id,ActivityItem.Production,product.Id,product.Value,
            product.UnitPrice,product.ProductUnitId);
        _activitiesItems.Add(item);
    }
    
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