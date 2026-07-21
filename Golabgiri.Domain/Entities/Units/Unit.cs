using Golabgiri.Domain.Entities.ActivitiesItems;
using Golabgiri.Domain.Entities.Productions;
using Golabgiri.Domain.Entities.Products;
using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Units;

public class Unit:BaseEntity
{
    private readonly List<Product> _products = []; 
    #region relationsh
    public  IReadOnlyCollection<Product> Product => _products.AsReadOnly(); 
    
    #endregion

    #region Constructors

    private Unit()
    {
        
    }

    public Unit(string name)
    {
        Guard.AgainstNullOrEmpty(name);
        Name = name;
    }

    #endregion

    #region Functions

    public void Update(string name)
    {
        Guard.AgainstNullOrEmpty(name);
        Name = name;
    }
    
    #endregion
}