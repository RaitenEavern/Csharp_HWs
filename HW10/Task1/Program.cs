
using System;
using System.Collections.Generic;

class Player
{
    public string Name = "";
    public int Kills = 0;
    public int Gold = 0;

    public event Action<string, int>? StatChanged;

    public void AddKill()
    {
        Kills++;
        StatChanged?.Invoke("Kills", Kills);
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        StatChanged?.Invoke("Gold", Gold);
    }
}

class AchievementSystem
{
    public List<string> Unlocked = new List<string>();

    public void Check(string stat, int value)
    {
        if (stat == "Kills" && value >= 1)
            Unlock("Первая кровь");

        if (stat == "Kills" && value >= 10)
            Unlock("Охотник");

        if (stat == "Gold" && value >= 100)
            Unlock("Богач");
    }

    public void Unlock(string name)
    {
        if (!Unlocked.Contains(name))
        {
            Unlocked.Add(name);
            Console.WriteLine($"Достижение разблокировано: {name}");
        }
    }
}

class Program
{
    static void Main()
    {
        Player player = new Player();
        player.Name = "Player1";

        AchievementSystem achievements = new AchievementSystem();

        player.StatChanged += achievements.Check;

        player.AddKill();

        for (int i = 0; i < 9; i++)
        {
            player.AddKill();
        }

        player.AddGold(150);

        Console.WriteLine("\nВсе открытые достижения:");

        foreach (string achievement in achievements.Unlocked)
        {
            Console.WriteLine(achievement);
        }
    }
}
