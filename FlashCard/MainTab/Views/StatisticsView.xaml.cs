using System.Windows;
using System.Windows.Controls;

namespace StudyMate
{
    public partial class StatisticsView : UserControl
    {
        public StatisticsView()
        {
            InitializeComponent();
            DeckItems.ItemsSource = SampleData.Decks;
        }
    }
}
