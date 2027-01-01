using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace StudyMate
{
    public partial class MainTemplate : Window
    {
        // Mỗi trang chỉ tạo một lần, ở lần mở đầu tiên, để giữ trạng thái khi đổi tab
        private DeckListView? _deckList;
        private CardManagerView? _cardManager;
        private PracticeView? _practice;
        private StatisticsView? _statistics;

        public MainTemplate()
        {
            InitializeComponent();
            TabDeckList.IsChecked = true;   // chọn ở đây vì Tab_Checked cần PageHost đã tạo xong
        }

        private void Tab_Checked(object sender, RoutedEventArgs e)
        {
            if (sender == TabDeckList) PageHost.Content = _deckList ??= new DeckListView();
            else if (sender == TabCardManager) PageHost.Content = _cardManager ??= new CardManagerView();
            else if (sender == TabPractice) PageHost.Content = _practice ??= new PracticeView();
            else if (sender == TabStatistics) PageHost.Content = _statistics ??= new StatisticsView();
        }

        // Phóng cả trang theo cửa sổ, 1344x697 là vùng nội dung của bản thiết kế
        private void PageArea_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double scale = Math.Clamp(Math.Min(e.NewSize.Width / 1344, e.NewSize.Height / 697), 1, 2);
            PageScale.ScaleX = PageScale.ScaleY = scale;
        }

        private void CreateDeck_Click(object sender, RoutedEventArgs e) 
        {
            TabDeckList.IsChecked = true;
            _deckList!.ShowCreatePanel();
        }

        public void OpenCards(Deck deck)
        {
            TabCardManager.IsChecked = true;
            _cardManager!.SelectDeck(deck.Id);
        }

        private void Min_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Max_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        // Khi phóng to, Windows đẩy viền cửa sổ ra ngoài mép màn hình: bù lại đúng bằng độ dày viền đó
        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);
            BorderThickness = new Thickness(WindowState == WindowState.Maximized ? GetFrameThickness() : 0);
        }

        private double GetFrameThickness()
        {
            const int SM_CXSIZEFRAME = 32, SM_CXPADDEDBORDER = 92;
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            uint ppi = (uint)dpi.PixelsPerInchX;
            return (GetSystemMetricsForDpi(SM_CXSIZEFRAME, ppi) + GetSystemMetricsForDpi(SM_CXPADDEDBORDER, ppi)) / dpi.DpiScaleX;
        }

        [DllImport("user32.dll")]
        private static extern int GetSystemMetricsForDpi(int index, uint dpi);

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
