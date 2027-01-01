using Microsoft.Data.SqlClient;

namespace StudyMate
{
    public record Deck(int Id, string Name, string Category, string Description, int Count, int Learned)
    {
        public int Percent => Count == 0 ? 0 : Learned * 100 / Count;
    }

    public record Card(int Id, int DeckId, string Front, string Back, bool IsLearned)
    {
        public string Status => IsLearned ? "Đã nhớ" : "Chưa nhớ";
    }

    public static class Database
    {
        private const string ConnectionString =
            @"[Them Connection String cua ban vao day]";

        private static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params (string, object)[] args)
        {
            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            foreach (var (name, value) in args) command.Parameters.AddWithValue(name, value);
            connection.Open();
            using var reader = command.ExecuteReader();
            var items = new List<T>();
            while (reader.Read()) items.Add(map(reader));
            return items;
        }

        private static void Execute(string sql, params (string, object)[] args) => Query(sql, _ => 0, args);

        public static List<Deck> GetDecks() => Query(
            @"SELECT d.DeckId, d.Name, d.Category, d.Description, COUNT(c.CardId),
                     ISNULL(SUM(CAST(c.IsLearned AS INT)), 0)
              FROM Decks d LEFT JOIN Cards c ON c.DeckId = d.DeckId
              GROUP BY d.DeckId, d.Name, d.Category, d.Description ORDER BY d.Name",
            x => new Deck(x.GetInt32(0), x.GetString(1), x.GetString(2), x.GetString(3), x.GetInt32(4), x.GetInt32(5)));

        // id = 0 nghĩa là thêm mới
        public static void SaveDeck(int id, string name, string category, string description) => Execute(
            id == 0 ? "INSERT INTO Decks (Name, Category, Description) VALUES (@name, @category, @description)"
                    : "UPDATE Decks SET Name = @name, Category = @category, Description = @description WHERE DeckId = @id",
            ("@id", id), ("@name", name), ("@category", category), ("@description", description));

        public static void DeleteDeck(int id) => Execute("DELETE FROM Decks WHERE DeckId = @id", ("@id", id));

        public static List<Card> GetCards(int deckId) => Query(
            "SELECT CardId, DeckId, Front, Back, IsLearned FROM Cards WHERE DeckId = @deckId ORDER BY CardId",
            x => new Card(x.GetInt32(0), x.GetInt32(1), x.GetString(2), x.GetString(3), x.GetBoolean(4)),
            ("@deckId", deckId));

        public static void SaveCard(int id, int deckId, string front, string back) => Execute(
            id == 0 ? "INSERT INTO Cards (DeckId, Front, Back) VALUES (@deckId, @front, @back)"
                    : "UPDATE Cards SET Front = @front, Back = @back WHERE CardId = @id",
            ("@id", id), ("@deckId", deckId), ("@front", front), ("@back", back));

        public static void DeleteCard(int id) => Execute("DELETE FROM Cards WHERE CardId = @id", ("@id", id));

        // Lưu kết quả một lần trả lời và cập nhật trạng thái thẻ
        public static void SaveResult(int cardId, string mode, bool isCorrect) => Execute(
            @"UPDATE Cards SET IsLearned = @correct WHERE CardId = @id;
              INSERT INTO StudyLogs (CardId, Mode, IsCorrect) VALUES (@id, @mode, @correct)",
            ("@id", cardId), ("@mode", mode), ("@correct", isCorrect));

        // Số lượt ôn theo từng ngày, mới nhất trước
        public static Dictionary<DateTime, int> GetDailyCounts() => Query(
            "SELECT CAST(StudiedAt AS DATE), COUNT(*) FROM StudyLogs GROUP BY CAST(StudiedAt AS DATE)",
            x => (Day: x.GetDateTime(0), Total: x.GetInt32(1))).ToDictionary(x => x.Day, x => x.Total);
    }
}
