Character hero1 = new Warrior("Arjun");
Character hero2 = new Mage("Maya");

Console.WriteLine($"{hero1.Name} - HP:{hero1.Health}");
Console.WriteLine($"{hero2.Name} - HP:{hero2.Health}");

hero1.Attack();
hero2.Attack();
