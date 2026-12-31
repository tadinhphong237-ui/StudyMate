using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class CardManagerView : UserControl
    {
        private Card? _card;

        public CardManagerView()
        {
            InitializeComponent();
            DeckBox.ItemsSource = SampleData.Decks;
            DeckBox.SelectedIndex = 0;
            CardItems.ItemsSource = SampleData.Cards;
        }

        public void SelectDeck(Deck deck) => DeckBox.SelectedItem = deck;

        private static Card CardOf(object sender) => (Card)((Button)sender).DataContext;

        private void ShowOverlay(bool editing)
        {
            EditForm.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
            FlipCard.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
            Overlay.Visibility = Visibility.Visible;
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            _card = CardOf(sender);
            FlipCard.Content = _card.Front;
            ShowOverlay(false);
        }

        private void Flip_Click(object sender, RoutedEventArgs e) =>
            FlipCard.Content = Equals(FlipCard.Content, _card!.Front) ? _card.Back : _card.Front;

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            FrontBox.Clear();
            BackBox.Clear();
            ShowOverlay(true);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var card = CardOf(sender);
            FrontBox.Text = card.Front;
            BackBox.Text = card.Back;
            ShowOverlay(true);
        }

        private void Delete_Click(object sender, RoutedEventArgs e) =>
            MessageBox.Show("Xóa thẻ này?", "Xác nhận", MessageBoxButton.YesNo);

        private void Close_Click(object sender, RoutedEventArgs e) => Overlay.Visibility = Visibility.Collapsed;
    }
}
