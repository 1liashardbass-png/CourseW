using CourseW.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.ObjectModel;


namespace CourseW.Data;

public class TaskRepository
{
    private const string FileName = "tasks.json";
    private readonly string filePath;

    public ObservableCollection<TaskItem> Tasks { get; private set; } = new();

    public TaskRepository()
    {
        filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            FileName);

        Load();
    }

    private void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Tasks = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json) ?? new();
        }
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(Tasks, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(filePath, json);
    }

        public void Add(TaskItem task)
    {
        task.Id = Tasks.Count == 0 ? 1 : Tasks.Max(t => t.Id) + 1;
        Tasks.Add(task);
        Save();
    }

    public void Delete(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            Tasks.Remove(task);
            Save();
        }
    }

    public void ToggleComplete(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            task.IsCompleted = !task.IsCompleted;
            Save();
        }
    }
}
