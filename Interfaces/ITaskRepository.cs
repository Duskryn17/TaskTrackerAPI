using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Interfaces;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    void Add(BaseTask task);
    BaseTask? GetById(Guid id);
}