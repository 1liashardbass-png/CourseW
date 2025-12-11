using CourseW.Pages;

namespace CourseW
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // регистрируем маршрут (если понадобится Shell-навигация по имени)
            Routing.RegisterRoute(nameof(TaskDetailsPage), typeof(TaskDetailsPage));
        }
    }
}
