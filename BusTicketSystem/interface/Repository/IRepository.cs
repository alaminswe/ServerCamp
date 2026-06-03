namespace BusTicketSystem.Interface;

public interface IRepository<T>
{
    public void Add(T item);

    public T? GetById(string id);

    public IEnumerable<T> GetAll();

    public bool Contains(string id);
}