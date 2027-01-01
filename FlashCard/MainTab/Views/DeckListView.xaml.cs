using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class DeckListView : UserControl
    {
        private const string AllCategories = "Tất cả danh mục";
        private List<Deck> _decks = new();
        private int _editingId;   // 0: đang tạo mới

        public DeckListView()
        {
            InitializeComponent();
            Loaded += (_, _) => Reload();
        }

        private void Reload()
        {
            _decks = Database.GetDecks();
            var selected = FilterBox.SelectedItem as string;
            var categories = _decks.Select(d => d.Category).Distinct().ToList();
            FilterBox.ItemsSource = categories.Prepend(AllCategories).ToList();
            FilterBox.SelectedItem = selected != null && categories.Contains(selected) ? selected : AllCategories;
            CategoryBox.Items.Clear();
            categories.ForEach(c => CategoryBox.Items.Add(c));
            TodayText.Text = $"{_decks.Sum(d => d.Count - d.Learned)} thẻ cần ôn";
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var category = FilterBox.SelectedItem as string;
            DeckItems.ItemsSource = _decks.Where(d =>
                (category is null or AllCategories || d.Category == category) &&
                d.Name.Contains(SearchBox.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();

        public void ShowCreatePanel() => ShowPanel(null);

        private void ShowPanel(Deck? deck)
        {
            _editingId = deck?.Id ?? 0;
            PanelTitle.Text = deck == null ? "Tạo bộ thẻ" : "Sửa bộ thẻ";
            NameBox.Text = deck?.Name ?? "";
            CategoryBox.Text = deck?.Category ?? "";
            DescriptionBox.Text = deck?.Description ?? "";
            CreatePanel.Visibility = Visibility.Visible;
        }

        private static Deck DeckOf(object sender) => (Deck)((Button)sender).DataContext;

        private void Edit_Click(object sender, RoutedEventArgs e) => ShowPanel(DeckOf(sender));

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim(), category = CategoryBox.Text.Trim();
            if (name == "" || category == "")
            {
                MessageBox.Show("Vui lòng nhập tên bộ thẻ và danh mục.");
                return;
            }
            Database.SaveDeck(_editingId, name, category, DescriptionBox.Text.Trim());
            CreatePanel.Visibility = Visibility.Collapsed;
            Reload();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var deck = DeckOf(sender);
            if (MessageBox.Show($"Xóa bộ \"{deck.Name}\" và toàn bộ thẻ?", "Xác nhận", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            Database.DeleteDeck(deck.Id);
            CreatePanel.Visibility = Visibility.Collapsed;
            Reload();
        }

        private void ClosePanel_Click(object sender, RoutedEventArgs e) => CreatePanel.Visibility = Visibility.Collapsed;

        private void OpenDeck_Click(object sender, RoutedEventArgs e) =>
            (Window.GetWindow(this) as MainTemplate)?.OpenCards(DeckOf(sender));
    }
}
