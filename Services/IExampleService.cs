using BasicAPI.Models;

namespace BasicAPI.Services;

public interface IExampleService
{
    IEnumerable<ExampleItem> GetAll();
    ExampleItem? GetById(int id);
    ExampleItem Create(ExampleItem item);
    bool Delete(int id);
}
