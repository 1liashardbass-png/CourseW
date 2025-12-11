using CourseW.Data;
using CourseW.Models;

namespace CourseW.Pages
{
    public partial class TaskDetailsPage : ContentPage
    {
        private readonly TaskRepository _repo;
        private TaskItem _task;

        // Конструктор принимает репозиторий и необязательную задачу
        public TaskDetailsPage(TaskRepository repo, TaskItem? task = null)
        {
            InitializeComponent();
            _repo = repo;
            if (task != null)
            {
                _task = task;
                LoadTaskToUi();
            }
            else
            {
                _task = new TaskItem { Date = DateTime.Today };
                DatePicker.Date = _task.Date;
            }
        }

        void LoadTaskToUi()
        {
            if (_task == null) return;
            TitleEntry.Text = _task.Title;
            DescriptionEditor.Text = _task.Description;
            DatePicker.Date = _task.Date;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            _task.Title = TitleEntry.Text ?? string.Empty;
            _task.Description = DescriptionEditor.Text ?? string.Empty;
            _task.Date = DatePicker.Date;

            // Если Id == 0 — считаем, что это новая задача
            if (_task.Id == 0)
                _repo.Add(_task);
            

            await Navigation.PopAsync();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_task == null || _task.Id == 0)
            {
                await Navigation.PopAsync();
                return;
            }

            bool ok = await DisplayAlert("Удалить", "Точно удалить задачу?", "Да", "Нет");
            if (!ok) return;

            _repo.Delete(_task.Id);
            await Navigation.PopAsync();

        }
    }
}
