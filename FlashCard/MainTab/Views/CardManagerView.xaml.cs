using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class CardManagerView : UserControl
    {
        private Card? _card;     // thẻ đang xem hoặc sửa, null: thêm mới
        private int _deckId;

        public CardManagerView()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                var decks = Database.GetDecks();
                var selected = decks.FirstOrDefault(d => d.Id == _deckId) ?? decks.FirstOrDefault();
                DeckBox.ItemsSource = decks;
                DeckBox.SelectedItem = selected;
                if (selected == null) CardItems.ItemsSource = null;
            };
        }

        public void SelectDeck(int deckId) => _deckId = deckId;

        private void Reload() => CardItems.ItemsSource = Database.GetCards(_deckId);

        private void Deck_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DeckBox.SelectedItem is not Deck deck) return;
            _deckId = deck.Id;
            Overlay.Visibility = Visibility.Collapsed;
            Reload();
        }

        private static Card CardOf(object sender) => (Card)((Button)sender).DataContext;

        private void ShowOverlay(Card? card, bool editing)
        {
            _card = card;
            FrontBox.Text = card?.Front ?? "";
            BackBox.Text = card?.Back ?? "";
            FlipCard.Content = card?.Front;
            EditForm.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
            FlipCard.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
            Overlay.Visibility = Visibility.Visible;
        }

        private void View_Click(object sender, RoutedEventArgs e) => ShowOverlay(CardOf(sender), false);

        private void Edit_Click(object sender, RoutedEventArgs e) => ShowOverlay(CardOf(sender), true);

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (DeckBox.SelectedItem == null) MessageBox.Show("Hãy tạo bộ thẻ trước.");
            else ShowOverlay(null, true);
        }

        private void Flip_Click(object sender, RoutedEventArgs e) =>
            FlipCard.Content = Equals(FlipCard.Content, _card!.Front) ? _card.Back : _card.Front;

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string front = FrontBox.Text.Trim(), back = BackBox.Text.Trim();
            if (front == "" || back == "")
            {
                MessageBox.Show("Vui lòng nhập đủ hai mặt thẻ.");
                return;
            }
            Database.SaveCard(_card?.Id ?? 0, _deckId, front, back);
            Overlay.Visibility = Visibility.Collapsed;
            Reload();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Xóa thẻ này?", "Xác nhận", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            Database.DeleteCard(CardOf(sender).Id);
            Reload();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Overlay.Visibility = Visibility.Collapsed;
    }
}
