using BusTicketSystem.Interface;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;

namespace BusTicketSystem.Service;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;

    private readonly IIdGenerator _idGenerator;

    public UserService( IRepository<User> userRepository, IIdGenerator idGenerator)
    {
        _userRepository = userRepository;
        _idGenerator = idGenerator;
    }

    public User CreateUser(string fullname, string mobileNumber, string email)
    {
        var user = new User(_idGenerator.GenerateUserId(), fullname, mobileNumber, email);
        _userRepository.Add(user);
        return user;
    }
    public IEnumerable<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }
    public User? GetUserById(string userId)
    {
        return _userRepository.GetById(userId);
    }
}