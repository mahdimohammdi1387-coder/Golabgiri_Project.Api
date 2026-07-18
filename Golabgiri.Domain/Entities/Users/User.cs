using Golabgiri.Domain.SharedKernels;
using Golabgiri.Domain.SharedKernels.BaseValids;

namespace Golabgiri.Domain.Entities.Users;

public class User:BaseEntity
{
    public string UserName { get;private set; } = null!;
    public string Password { get;private set; } = null!;

    #region Constructors

    private User()
    {
        
    }

    public User(long userId, string userName, string password)
    {
        Guard.AgainstInvalidId(userId);
        Guard.AgainstNullOrEmpty(userName);
        Guard.AgainstNullOrEmpty(password);
        UserName = userName;
        Password = password;
        Id = userId;
    }

    #endregion
    
}