namespace StudyMate
{
    // Dữ liệu mẫu để xem giao diện, sau này thay bằng dữ liệu từ database
    public record Deck(string Name, string Category, int Count, int Percent);
    public record Card(string Front, string Back, string Status);

    public static class SampleData
    {
        public static List<Deck> Decks { get; } = new()
        {
            new("Từ vựng TOEIC", "Ngoại ngữ", 40, 65),
            new("Mạng máy tính", "CNTT", 32, 30),
            new("Hệ điều hành", "CNTT", 28, 80),
        };
        public static List<Card> Cards { get; } = new()
        {
            new("Deadlock", "Tắc nghẽn", "Đã nhớ"),
            new("Semaphore", "Cờ hiệu đồng bộ", "Chưa nhớ"),
        };
    }
}
