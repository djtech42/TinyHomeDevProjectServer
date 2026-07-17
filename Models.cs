class Task
(
    Guid id, 
    string taskDescription, 
    DateTimeOffset createdDate, 
    DateTimeOffset dueDate, 
    bool completed
)
{
    public Guid Id { get; set; } = id;
    public string TaskDescription { get; set; } = taskDescription;
    public DateTimeOffset CreatedDate { get; set; } = createdDate;
    public DateTimeOffset DueDate { get; set; } = dueDate;
    public bool Completed { get; set; } = completed;
}

record TaskBody
(
    string TaskDescription, 
    DateTimeOffset DueDate, 
    bool Completed
);