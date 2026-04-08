using ToDo_App.ViewModels;
using ToDo_App.Views;

namespace ToDo_App
{
    internal static class Program
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=TodoAppDb;Username=postgres;Password=780912";

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var viewModel = new TodoViewModel(ConnectionString);
            Application.Run(new MainForm(viewModel));
        }
    }
}
