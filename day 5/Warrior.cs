public class Warrior : Character
{
    public Warrior(string name) : base(name) { }

    public void HeavySlash() =>
        Console.WriteLine($"{Name} uses HeavySlash!");

    public override void Attack() =>
        Console.WriteLine($"{Name} swings sword!");
}