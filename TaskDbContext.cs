using Microsoft.EntityFrameworkCore;

class TaskDbContext(DbContextOptions<TaskDbContext> options) : DbContext(options)
{
    private DbSet<Task> TasksDbSet => Set<Task>();


    private static Guid GeneratedId() => Guid.NewGuid();


    public async Task<List<Task>> FetchedTasksAsync() => await TasksDbSet.ToListAsync();

    public async Task<List<Task>> FetchedCompletedTasksAsync() => await TasksDbSet
        .Where(t => t.Completed)
        .ToListAsync();
        
    public async Task<List<Task>> FetchedIncompleteTasksAsync() => await TasksDbSet
        .Where(t => !t.Completed)
        .ToListAsync();


    public async Task<Task?> FetchedTaskAsync(Guid id) => await TasksDbSet.FindAsync(id);


    public async Task<Task> CreatedTaskAsync(TaskBody taskBody)
    {
        var now = DateTimeOffset.Now;
        var createdDate = now.AddTicks( - (now.Ticks % TimeSpan.TicksPerSecond)); // Truncate fractional seconds for pre-iOS 26 parsing compatibility

        var newTask = new Task(
            GeneratedId(), 
            taskBody.TaskDescription, 
            createdDate, 
            taskBody.DueDate, 
            taskBody.Completed
        );

        await TasksDbSet.AddAsync(newTask);
        await SaveChangesAsync();

        return newTask;
    }

    public async Task<Task?> UpdatedTaskAsync(Guid id, TaskBody taskBody)
    {
        var existingTask = await FetchedTaskAsync(id);

        if (existingTask is null)
        {
            return null;
        }

        existingTask.TaskDescription = taskBody.TaskDescription;
        existingTask.DueDate = taskBody.DueDate;
        existingTask.Completed = taskBody.Completed;
        await SaveChangesAsync();

        return existingTask;
    }

    public async Task<bool> DeleteTaskAsync(Guid id) 
    {
        var task = await FetchedTaskAsync(id);
        
        if (task == null) 
        {
            return false;
        }

        TasksDbSet.Remove(task);
        await SaveChangesAsync();

        return true;
    }

    public async void ResetData() => await TasksDbSet.ExecuteDeleteAsync();
}