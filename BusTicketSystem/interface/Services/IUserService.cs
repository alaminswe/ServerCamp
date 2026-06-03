using BusTicketSystem.Models;

namespace BusTicketSystem.Interface.Service;

public interface IUserService
{
    public User CreateUser(string fullname, string mobileNumber, string email);
    public IEnumerable<User> GetAllUsers();
    public User? GetUserById(string userId);
}