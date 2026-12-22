public class Character
{
    public Character(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public int Health { get; private set; } = 100;

    public int TakeDamage(int damage)
    {
        if (damage > 0)
        {
            Health = Math.Max(0, Health - damage);
        }

        return Health;
    }

    public virtual void Attack() =>
        Console.WriteLine($"{Name} attacks!");

    public void Attack(int power) =>
        Console.WriteLine($"{Name} deals {power} dmg!");
}

