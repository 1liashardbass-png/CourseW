using CourseW.Data;
using CourseW.Models;
using CourseW.Pages; 

namespace CourseW;

public partial class MainPage : ContentPage
{
    private readonly TaskRepository _repo;

    public MainPage(TaskRepository repo)
    {
        InitializeComponent();
        _repo = repo;

        TasksView.ItemsSource = _repo.Tasks;
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TaskDetailsPage(_repo));
    }

    private async void OnTaskSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TaskItem task)
        {
            await Navigation.PushAsync(new TaskDetailsPage(_repo, task));
        }

        TasksView.SelectedItem = null;
    }

    private void OnTaskCompletedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkbox && checkbox.BindingContext is TaskItem task)
        {
            _repo.ToggleComplete(task.Id);
        }
    }
    private async void OnTaskEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            if (btn.CommandParameter is TaskItem task)
            {
                await Navigation.PushAsync(new TaskDetailsPage(_repo, task));
            }
            else if (btn.BindingContext is TaskItem ctxTask)
            {
                await Navigation.PushAsync(new TaskDetailsPage(_repo, ctxTask));
            }
        }
    }

}
