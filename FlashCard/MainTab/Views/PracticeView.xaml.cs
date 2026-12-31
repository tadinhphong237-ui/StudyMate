using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class PracticeView : UserControl
    {
        public PracticeView()
        {
            InitializeComponent();
            DeckBox.ItemsSource = SampleData.Decks;
            DeckBox.SelectedIndex = 0;
            // Thêm chức năng mới: thêm một tên vào danh sách này
            Modes.ItemsSource = new[] { "Lật thẻ", "Ghép cột", "Gõ đáp án", "Trắc nghiệm" };
        }

        private void Mode_Click(object sender, RoutedEventArgs e)
        {
            ModeTitle.Text = $"{((Button)sender).Content} - {((Deck)DeckBox.SelectedItem).Name}";
            Menu.Visibility = Visibility.Collapsed;
            ModePage.Visibility = Visibility.Visible;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ModePage.Visibility = Visibility.Collapsed;
            Menu.Visibility = Visibility.Visible;
        }
    }
}
