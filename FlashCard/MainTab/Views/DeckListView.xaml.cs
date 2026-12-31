using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class DeckListView : UserControl
    {
        public DeckListView()
        {
            InitializeComponent();
            DeckItems.ItemsSource = SampleData.Decks;
        }

        public void ShowCreatePanel() => CreatePanel.Visibility = Visibility.Visible;

        private void ClosePanel_Click(object sender, RoutedEventArgs e) => CreatePanel.Visibility = Visibility.Collapsed;

        private void OpenDeck_Click(object sender, RoutedEventArgs e)
        {
            var deck = (Deck)((Button)sender).DataContext;
            (Window.GetWindow(this) as MainTemplate)?.OpenCards(deck);
        }
    }
}
