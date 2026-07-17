using Microsoft.EntityFrameworkCore;

// Use builder to configure services and build the application
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// Create database if it doesn't exist yet
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    db.Database.EnsureCreated();
}


// Routes
app.MapGet("/tasks", async (bool? completed, string? sort_by, TaskDbContext db) =>
{
    List<Task> tasks;

    if (completed.HasValue)
    {
        // Filter tasks based on the completed query parameter
        tasks = completed.Value ? await db.FetchedCompletedTasksAsync() : await db.FetchedIncompleteTasksAsync();
    }
    else
    {
        // If no completed query parameter is provided, fetch all tasks
        tasks = await db.FetchedTasksAsync();
    }

    if (!string.IsNullOrEmpty(sort_by))
    {
        // Sort filtered/all tasks based on the sort_by query parameter
        switch (sort_by)
        {
            case "+dueDate":
                tasks = tasks.OrderBy(t => t.DueDate).ToList();
                break;
            case "-dueDate":
                tasks = tasks.OrderByDescending(t => t.DueDate).ToList();
                break;
            case "+createdDate":
                tasks = tasks.OrderBy(t => t.CreatedDate).ToList();
                break;
            case "-createdDate":
                tasks = tasks.OrderByDescending(t => t.CreatedDate).ToList();
                break;
            default:
                return Results.BadRequest($"Invalid sort_by value: {sort_by}. Valid values are '+dueDate', '-dueDate', '+createdDate', or '-createdDate'.");
        }
    }

    return _200_OK(tasks);
})
.WithName("GetTasks")
.WithOpenApi();

app.MapGet("/tasks/{id}", async (Guid id, TaskDbContext db) =>
{
    var task = await db.FetchedTaskAsync(id);

    if (task is null)
    {
        return _404_Task_NotFound(id);
    }

    return _200_OK(task);
})
.WithName("GetTask")
.WithOpenApi();

app.MapPost("/tasks", async (TaskBody taskBody, TaskDbContext db) =>
{
    var createdTask = await db.CreatedTaskAsync(taskBody);

    return _201_Created($"/tasks/{createdTask.Id}", createdTask);
})
.WithName("CreateTask")
.WithOpenApi();

app.MapPut("/tasks/{id}", async (Guid id, TaskBody taskBody, TaskDbContext db) =>
{
    var updatedTask = await db.UpdatedTaskAsync(id, taskBody);

    if (updatedTask is null)
    {
        return _404_Task_NotFound(id);
    }

    return _200_OK(updatedTask);
})
.WithName("UpdateTask")
.WithOpenApi();

app.MapDelete("/tasks/{id}", async (Guid id, TaskDbContext db) =>
{
    var deleted = await db.DeleteTaskAsync(id);

    if (!deleted)
    {
        return _404_Task_NotFound(id);
    }

    return _200_OK(null);
})
.WithName("DeleteTask")
.WithOpenApi();

app.MapPost("/reset",  (TaskDbContext db) =>
{
    db.ResetData();
    return _200_OK("All tasks have been deleted.");
})
.WithName("ResetData")
.WithOpenApi();


app.Run();


// HTTP Response Results
static IResult _200_OK(object? result) 
    => Results.Ok(result);

static IResult _201_Created(string location, object result) 
    => Results.Created(location, result);

static IResult _404_NotFound(string message) 
    => Results.NotFound(message);

static IResult _404_Task_NotFound(Guid id) 
    => _404_NotFound($"Task with ID {id} not found.");