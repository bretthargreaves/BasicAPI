using BasicAPI.Models;

namespace BasicAPI.Services;

public class ExampleService : IExampleService
{
    private readonly List<ExampleItem> _store = [];
    private int _nextId = 1;

    public IEnumerable<ExampleItem> GetAll() => _store;

    public ExampleItem? GetById(int id) =>
        _store.FirstOrDefault(x => x.Id == id);

    public ExampleItem Create(ExampleItem item)
    {
        item.Id = _nextId++;
        item.CreatedAt = DateTime.UtcNow;
        _store.Add(item);
        return item;
    }

    public bool Delete(int id)
    {
        var item = _store.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _store.Remove(item);
        return true;
    }
}
