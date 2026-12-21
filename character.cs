
using System;

public interface IFlyable
{
    void Fly();
}

public class Character
{
    public virtual void Attack()
    {
        Console.WriteLine("Character attacks.");
    }
}

public class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Warrior attacks with a sword.");
    }
}

public class Mage : Character, IFlyable
{
    public override void Attack()
    {
        Console.WriteLine("Mage attacks with a spell.");
    }

    public void Fly()
    {
        Console.WriteLine("Mage flies using magic.");
    }

    public void Heal()
    {
        Console.WriteLine("Mage heals an ally.");
    }
}

public class Program
{
    public static void Main()
    {
        Character c1 = new Character();
        Warrior w1 = new Warrior();
        Mage m1 = new Mage();

        c1.Attack();
        w1.Attack();
        m1.Attack();
        m1.Heal();
        m1.Fly();
    }
}
