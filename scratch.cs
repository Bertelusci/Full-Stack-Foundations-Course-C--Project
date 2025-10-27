static void CompleteTask()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks available to complete.");
        return;
    }
    Console.Write("Enter the task number to mark as completed: ");
    if (int.TryParse(Console.ReadLine(), out int taskNumber)
    && taskNumber > 0
    && taskNumber <= tasks.Count
    )
    {
        taskStatus[taskNumber - 1] = true;
        Console.WriteLine("Task marked as completed.");
    }
    else
    {
        Console.WriteLine("Invalid task number.");
    }
}

static void ViewTasks()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks available.");
        return;
    }
    Console.WriteLine("Tasks:");
    for (int i = 0; i < tasks.Count; i++)
    {
        string status = taskStatus[i] ? "Completed" : "Pending";
        Console.WriteLine($"{i + 1}. {tasks[i]} - {status}");
    }
}