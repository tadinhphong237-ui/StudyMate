using System.Configuration;
using System.Data;
using System.Windows;

namespace StudyMate
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App() => DispatcherUnhandledException += (_, e) =>
        {
            MessageBox.Show(e.Exception.Message, "Lỗi");
            e.Handled = true;
        };

    }

}
