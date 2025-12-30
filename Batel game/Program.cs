using System;
public class Game
{
    public void Battle(Character c1, Character c2)
    {
        Console.WriteLine($"\n--- Battle between {c1.Name} and {c2.Name} ---");
        while (c1.IsAlive && c2.IsAlive)
        {
            c1.Attack(c2);
            if (c2.IsAlive)
                c2.Attack(c1);
        }

        if (c1.IsAlive)
            Console.WriteLine($"{c1.Name} wins!");
        else
            Console.WriteLine($"{c2.Name} wins!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Warrior warrior = new Warrior("Arthur", 100, 30, 10);
        Mage mage = new Mage("Merlin", 80, 25, 5);
        Dragon dragon = new Dragon("Smaug", 150, 40, 20);

        // Test special actions
        warrior.Attack(mage);
        mage.Defend();
        dragon.BreatheFire(warrior);
        dragon.Defend();
        warrior.Defend();

        // Simulate battles
        Game game = new Game();
        game.Battle(warrior, mage);    // Arthur vs Merlin
        game.Battle(dragon, warrior);  // Smaug vs Arthur
        game.Battle(mage, dragon);     // Merlin vs Smaug

        Console.ReadKey();
    }
}
