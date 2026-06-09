using BasicAPI.Models;

namespace BasicAPI.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _store = [];
    private int _nextId = 1;

    public IEnumerable<TaskItem> GetAll() => _store;

    public TaskItem? GetById(int id) =>
        _store.FirstOrDefault(x => x.Id == id);

    public TaskItem Create(TaskItem item)
    {
        item.Id = _nextId++;
        item.CreatedAt = DateTime.UtcNow;
        _store.Add(item);
        return item;
    }

    public bool Update(int id, TaskItem item)
    {
        var existing = _store.FirstOrDefault(x => x.Id == id);
        if (existing is null) return false;
        existing.TaskName = item.TaskName;
        existing.Description = item.Description;
        existing.Completed = item.Completed;
        existing.DueDate = item.DueDate;
        return true;
    }

    public bool Delete(int id)
    {
        var item = _store.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _store.Remove(item);
        return true;
    }
}
