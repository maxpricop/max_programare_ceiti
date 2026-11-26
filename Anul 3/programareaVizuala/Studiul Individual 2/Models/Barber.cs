namespace BarberDesk.Models;

public sealed record Barber(long Id, string Name) {
    public override string ToString() => Name;
}
