using BusTicketSystem.Interface;
using BusTicketSystem.Models;

namespace BusTicketSystem.Repositories;
public class UserRepository : IRepository<User>
{
    private readonly Dictionary<string, User> _users = new();

    // Add()
    public void Add(User user)
    {
        _users[user.UserId] = user;
    }

    // GetById()
    public User? GetById(string id)
    {
        return _users.TryGetValue(id, out var user) ? user : null;
    }

    // GetAll()
    public IEnumerable<User> GetAll()=>_users.Values;

    // Contains()
    public bool Contains(string id)
    {
        return _users.ContainsKey(id);
    }

}

