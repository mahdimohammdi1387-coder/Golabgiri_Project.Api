using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Units;
using Golabgiri.Domain.Enums;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Products;

public class Product : BaseEntity
{
    private readonly List<Production> _productions = [];

    public decimal Value { get; private set; }
    public long ProductUnitId { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string? Description { get; private set; }

    #region Relations
    
    public IReadOnlyCollection<Production> Productions => _productions.AsReadOnly();
    #endregion

    #region Constructors

    private Product() { }


    public Product(long id,string name, long productUnitId,decimal unitPrice ,string? description = null)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstNullOrEmpty(name);
        Guard.AgainstInvalidId(productUnitId);
        Id = id;
        Name = name;
        Value = 0;
        ProductUnitId = productUnitId;
        UnitPrice = unitPrice;
        Description = description;
        
    }

    #endregion

    #region Functions

    public void AddProduction(string description)
    {
        var production=new Production(_productions.Count+1,Id,UnitPrice,Value,ProductUnitId,description);
        _productions.Add(production);
    }

    public void Update(string name,long productUnitId,decimal unitPrice,string? description = null)
    {
        Guard.AgainstNullOrEmpty(name);
        Guard.AgainstInvalidId(productUnitId);
        Guard.AgainstNegativeAmount(unitPrice);
        Name = name;
        ProductUnitId = productUnitId;
        UnitPrice = unitPrice;
        Description = description;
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