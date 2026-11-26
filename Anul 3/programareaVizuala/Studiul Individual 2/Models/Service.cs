namespace BarberDesk.Models;

public class Service {
    public long? Id { get; internal set; }
    public string Name { get; set; } = "";
    public int Minutes {
        get; set;
    }

    public decimal Price {
        get; set;
    }

    public bool Matches(Service other) {
        return Id == other.Id && Name == other.Name && Minutes == other.Minutes && Price == other.Price;
    }

    public override string ToString() {
        return $"{Name} • {Minutes} min • {Price:0.##} MDL";
    }
}
