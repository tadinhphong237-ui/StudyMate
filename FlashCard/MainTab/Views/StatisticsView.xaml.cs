using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class StatisticsView : UserControl
    {
        public StatisticsView()
        {
            InitializeComponent();
            Loaded += (_, _) => Reload();
        }

        private void Reload()
        {
            var decks = Database.GetDecks();
            var counts = Database.GetDailyCounts();
            DeckItems.ItemsSource = decks;
            DeckTotal.Text = decks.Count.ToString();
            CardTotal.Text = decks.Sum(d => d.Count).ToString();
            LearnedTotal.Text = decks.Sum(d => d.Learned).ToString();

            // Chuỗi ngày vẫn giữ nếu hôm nay chưa học nhưng hôm qua có học
            var day = counts.ContainsKey(DateTime.Today) ? DateTime.Today : DateTime.Today.AddDays(-1);
            int streak = 0;
            while (counts.ContainsKey(day.AddDays(-streak))) streak++;
            Streak.Text = streak.ToString();

            var week = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(i - 6))
                .Select(d => (Date: d, Total: counts.GetValueOrDefault(d))).ToList();
            int max = Math.Max(1, week.Max(x => x.Total));
            Bars.ItemsSource = week.Select(x => new { Day = x.Date.ToString("dd/MM"), x.Total, Height = 100.0 * x.Total / max }).ToList();
        }
    }
}
