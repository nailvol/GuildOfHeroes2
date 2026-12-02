
public class Game {
    private string _name = "Без названия";

    public string Name {
        get {
            return _name;
        }

        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _name = "Без названия";
            }
            else {
                _name = value.Trim();
            }
        }
    }

    public string Releasedate { get; private set; }
    public string Genre { get; private set; }
    public double Rating { get; private set; }

    public Game(string name, string releasedate, string genre, double rating) {
        Name = name;
        Releasedate = releasedate;
        Genre = genre;

        if (rating < 0) {
            Rating = 0;
        }
        else if (rating > 10) {
            Rating = 10;
        }
        else {
            Rating = rating;
        }
    }

    public void updateRating(double newRating) {
        if (newRating < 0 || newRating > 10) {
            return;
        }

        Rating = newRating;
    }

    public void PrintInfo() {
        Console.WriteLine($"Название: {Name}");
        Console.WriteLine($"Дата выхода: {Releasedate}");
        Console.WriteLine($"Жанр: {Genre}");
        Console.WriteLine($"Рейтинг: {Rating}");
    }
}
