using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Products;

public class Product : BaseEntity
{
    private readonly List<ActivitiesItem> _activitiesItems = new();
    private readonly List<Production> _productions = new();

    public decimal Value { get; private set; }
    public long ProductUnitId { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string? Description { get; private set; }

    #region Relations

    public Unit Unit { get; private set; } = null!;
    public IReadOnlyCollection<ActivitiesItem> ActivitiesItems => _activitiesItems.AsReadOnly();
    public IReadOnlyCollection<Production> Productions => _productions.AsReadOnly();
    #endregion

    #region Constructors

    private Product() { }


    public Product(long id,string name, decimal value, long productUnitId, decimal unitPrice, string? description = null)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstNullOrEmpty(name);
        Guard.AgainstNegativeValue(value);
        Guard.AgainstNegativeAmount(unitPrice);
        Guard.AgainstInvalidId(productUnitId);
        Id = id;
        Name = name;
        Value = value;
        ProductUnitId = productUnitId;
        UnitPrice = unitPrice;
        Description = description;
        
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