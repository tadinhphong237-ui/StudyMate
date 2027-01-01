using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class PracticeView : UserControl
    {
        private const string Flip = "Lật thẻ", Matching = "Ghép cột", Typing = "Gõ đáp án", Quiz = "Trắc nghiệm";

        private string _mode = Flip;
        private List<Card> _cards = new();
        private int _index, _correct, _matched, _pairs;
        private bool _answered;
        private Button? _left, _right;   // cặp đang chọn khi ghép cột

        public PracticeView()
        {
            InitializeComponent();
            // Thêm chức năng mới: thêm tên vào đây và xử lý trong ShowQuestion
            Modes.ItemsSource = new[] { Flip, Matching, Typing, Quiz };
            Loaded += (_, _) =>
            {
                Back_Click(this, new RoutedEventArgs());
                DeckBox.ItemsSource = Database.GetDecks();
                DeckBox.SelectedIndex = 0;
            };
        }

        private void Mode_Click(object sender, RoutedEventArgs e)
        {
            if (DeckBox.SelectedItem is not Deck deck) return;
            _mode = (string)((Button)sender).Content;
            _cards = Database.GetCards(deck.Id).OrderBy(_ => Random.Shared.Next()).ToList();
            int minimum = _mode is Quiz or Matching ? 2 : 1;
            if (_cards.Count < minimum)
            {
                MessageBox.Show($"Bộ thẻ cần ít nhất {minimum} thẻ.");
                return;
            }
            _index = _correct = 0;
            ModeTitle.Text = $"{_mode} - {deck.Name}";
            Menu.Visibility = Visibility.Collapsed;
            ModePage.Visibility = Visibility.Visible;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            Options.Children.Clear();
            Feedback.Text = "";
            AnswerBox.Clear();
            _answered = false;
            TypePanel.Visibility = _mode == Typing ? Visibility.Visible : Visibility.Collapsed;
            Prompt.Visibility = _mode == Matching ? Visibility.Collapsed : Visibility.Visible;
            NextButton.Visibility = Visibility.Collapsed;

            if (_mode == Matching) { ShowMatching(); return; }

            var card = _cards[_index];
            Prompt.Content = card.Front;
            if (_mode == Flip)
            {
                Options.Columns = 2;
                AddOption("Đã nhớ", (_, _) => Answer(true));
                AddOption("Chưa nhớ", (_, _) => Answer(false));
            }
            else if (_mode == Quiz)
            {
                Options.Columns = 2;
                var choices = _cards.Select(c => c.Back).Where(b => b != card.Back).Distinct()
                    .OrderBy(_ => Random.Shared.Next()).Take(3).Append(card.Back)
                    .OrderBy(_ => Random.Shared.Next());
                foreach (var choice in choices) AddOption(choice, (_, _) => Answer(choice == card.Back));
            }
            else AnswerBox.Focus();
        }

        private Button AddOption(string text, RoutedEventHandler onClick)
        {
            var button = new Button
            {
                Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap },
                Style = (Style)FindResource("Btn"), MinHeight = 48, Tag = text
            };
            button.Click += onClick;
            Options.Children.Add(button);
            return button;
        }

        private void Answer(bool isCorrect)
        {
            if (_answered) return;
            _answered = true;
            var card = _cards[_index];
            Database.SaveResult(card.Id, _mode, isCorrect);
            if (isCorrect) _correct++;
            Feedback.Text = isCorrect ? "Chính xác!" : $"Đáp án: {card.Back}";
            NextButton.Visibility = Visibility.Visible;
        }

        private void Prompt_Click(object sender, RoutedEventArgs e)
        {
            if (_mode != Flip || _index >= _cards.Count) return;
            var card = _cards[_index];
            Prompt.Content = Equals(Prompt.Content, card.Front) ? card.Back : card.Front;
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            if (AnswerBox.Text.Trim() == "" || _index >= _cards.Count) return;
            Answer(string.Equals(AnswerBox.Text.Trim(), _cards[_index].Back.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            _index += _mode == Matching ? _pairs : 1;
            if (_index < _cards.Count) { ShowQuestion(); return; }

            Options.Children.Clear();
            TypePanel.Visibility = NextButton.Visibility = Visibility.Collapsed;
            Prompt.Visibility = Visibility.Visible;
            Prompt.Content = "Hoàn thành!";
            Feedback.Text = _mode == Matching ? "" : $"Đúng {_correct}/{_cards.Count} thẻ";
        }

        // Mỗi lượt ghép tối đa 5 cặp: cột trái là mặt trước, cột phải là mặt sau
        private void ShowMatching()
        {
            var pairs = _cards.Skip(_index).Take(5).ToList();
            var backs = pairs.OrderBy(_ => Random.Shared.Next()).ToList();
            _pairs = pairs.Count;
            _matched = 0;
            _left = _right = null;
            Options.Columns = 2;
            for (int i = 0; i < _pairs; i++)
            {
                Card front = pairs[i], back = backs[i];
                AddOption(front.Front, (s, _) => Pick(ref _left, (Button)s)).DataContext = front;
                AddOption(back.Back, (s, _) => Pick(ref _right, (Button)s)).DataContext = back;
            }
        }

        private void Pick(ref Button? slot, Button button)
        {
            if (slot != null) slot.Opacity = 1;
            slot = button;
            button.Opacity = 0.6;
            if (_left == null || _right == null) return;

            var card = (Card)_left.DataContext;
            bool isCorrect = card.Back == ((Card)_right.DataContext).Back;
            Database.SaveResult(card.Id, _mode, isCorrect);
            Feedback.Text = isCorrect ? "Chính xác!" : "Chưa đúng, thử lại.";
            foreach (var item in new[] { _left, _right })
            {
                item.IsEnabled = !isCorrect;
                item.Opacity = isCorrect ? 0.3 : 1;
            }
            _left = _right = null;
            if (isCorrect && ++_matched == _pairs) NextButton.Visibility = Visibility.Visible;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            ModePage.Visibility = Visibility.Collapsed;
            Menu.Visibility = Visibility.Visible;
        }
    }
}
