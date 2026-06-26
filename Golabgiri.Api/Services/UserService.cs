using Golabgiri.Api.IServices;
using Golabgiri.Api.Models;

namespace Golabgiri.Api.Services;

public class UserService:IUserService
{
    private static List<User> _users = [];
    public void Add(User user)
    {
        _users.Add(user);
    }

    public List<User> Get()
    {
        return  _users;
    }

    public void Update(User user)
    {
        var exist = _users.FindIndex(x => x.Id == user.Id);
        if (exist != -1)
        {
            _users[exist]= user;
        }
    }

    public void Remove(User user)
    {
        _users.Remove(user);
    }
}