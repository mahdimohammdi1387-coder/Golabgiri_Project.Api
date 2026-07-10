using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Units;

public class Unit:BaseEntity
{
    private readonly List<ActivitiesItem> _activitiesItems = new();
    private readonly List<Production> _productions = new();
    private readonly List<Product> _products = new(); 
    #region relations
    public  IReadOnlyCollection<Product> Product => _products.AsReadOnly(); 
    public  IReadOnlyCollection<Production> Production => _productions.AsReadOnly();
    public  IReadOnlyCollection<ActivitiesItem> ActivitiesItem => _activitiesItems.AsReadOnly();
    #endregion

    #region Constructors

    private Unit()
    {
        
    }

    public Unit(long id, string name)
    {
        Guard.AgainstInvalidId(id);
        Guard.AgainstNullOrEmpty(name);
        Id = id;
        Name = name;
    }

    #endregion
}