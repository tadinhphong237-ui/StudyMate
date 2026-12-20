using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace StudyMate
{
    public partial class MainTemplate : Window
    {
        public MainTemplate()
        {
            InitializeComponent();
        }
        private void Min_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Max_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);
            BorderThickness = WindowState == WindowState.Maximized ? new Thickness(7) : new Thickness(0);
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            if (btn.ContextMenu == null) return;   // chưa có menu thì bỏ qua

            btn.ContextMenu.PlacementTarget = btn;
            btn.ContextMenu.Placement = PlacementMode.Bottom;
            btn.ContextMenu.IsOpen = true;
        }
    }
}
