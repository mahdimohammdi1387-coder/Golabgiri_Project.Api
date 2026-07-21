using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Users;

public class User:BaseEntityId
{
    public string UserName { get;private set; } = null!;
    public string Password { get;private set; } = null!;

    #region Constructors

    private User()
    {
        
    }

    public User(string userName, string password)
    {
        Guard.AgainstNullOrEmpty(userName);
        Guard.AgainstNullOrEmpty(password);
        UserName = userName;
        Password = password;
    }

    #endregion

    #region Functions

    public void Update(string userName, string password)
    {
        Guard.AgainstNullOrEmpty(userName);
        Guard.AgainstNullOrEmpty(password);
        UserName = userName;
        Password = password;
    }

    #endregion
}