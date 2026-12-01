using System;
using System.Collections.Generic;

interface IStatusEffect
{
    string Name { get; }
    int RemainingTurns { get; set; }
    bool CanStack { get; }

    void Apply(Character character);
    bool DecreaseDuration();
}

abstract class StatusEffect : IStatusEffect
{
    public abstract string Name { get; }
    public int RemainingTurns { get; set; }
    public abstract bool CanStack { get; }

    public abstract void Apply(Character character);

    public bool DecreaseDuration()
    {
        RemainingTurns--;
        return RemainingTurns <= 0;
    }
}

class PoisonEffect : StatusEffect
{
    public override string Name => "Отравление";
    public override bool CanStack => true;

    public PoisonEffect()
    {
        RemainingTurns = 3;
    }

    public override void Apply(Character character)
    {
        character.HP = Math.Max(0, character.HP - 10);
    }
}

class BurnEffect : StatusEffect
{
    public override string Name => "Горение";
    public override bool CanStack => false;

    public BurnEffect()
    {
        RemainingTurns = 2;
    }

    public override void Apply(Character character)
    {
        int damage = Math.Max(0, 15 - character.Armor);
        character.HP = Math.Max(0, character.HP - damage);
    }
}

class RegenerationEffect : StatusEffect
{
    public override string Name => "Регенерация";
    public override bool CanStack => false;

    public RegenerationEffect()
    {
        RemainingTurns = 4;
    }

    public override void Apply(Character character)
    {
        if (character.HP > 0)
        {
            character.HP = Math.Min(character.MaxHP, character.HP + 5);
        }
    }
}

class FreezeEffect : StatusEffect
{
    public override string Name => "Заморозка";
    public override bool CanStack => false;

    public FreezeEffect()
    {
        RemainingTurns = 1;
    }

    public override void Apply(Character character)
    {
        character.CanAct = false;
    }
}

class Character
{
    public string Name;
    public int HP;
    public int MaxHP;
    public int Armor;
    public bool CanAct = true;

    private List<IStatusEffect> effects =
        new List<IStatusEffect>();

    public Character(string name, int hp, int armor)
    {
        Name = name;
        HP = hp;
        MaxHP = hp;
        Armor = armor;
    }

    public void ApplyEffect(IStatusEffect effect)
    {
        foreach (IStatusEffect active in effects)
        {
            if (active.Name == effect.Name)
            {
                if (active.CanStack)
                {
                    active.RemainingTurns += effect.RemainingTurns;
                }
                else
                {
                    active.RemainingTurns = effect.RemainingTurns;
                }

                return;
            }
        }

        effects.Add(effect);
    }

    public void ProcessTurn()
    {
        CanAct = true;

        for (int i = 0; i < effects.Count; i++)
        {
            effects[i].Apply(this);

            if (effects[i].DecreaseDuration())
            {
                effects.RemoveAt(i);
                i--;
            }
        }

        if (HP <= 0)
        {
            CanAct = false;
        }
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Персонаж: {Name}");
        Console.WriteLine($"Здоровье: {HP}/{MaxHP}");
        Console.WriteLine($"Броня: {Armor}");
        Console.WriteLine($"Может действовать: {CanAct}");

        Console.WriteLine("Активные эффекты:");

        foreach (IStatusEffect effect in effects)
        {
            Console.WriteLine(
                $"{effect.Name}: {effect.RemainingTurns} ходов");
        }

        if (effects.Count == 0)
        {
            Console.WriteLine("Нет активных эффектов");
        }
    }
}

class Program
{
    static void Main()
    {
        Character player = new Character("Герой", 100, 5);

        player.ApplyEffect(new PoisonEffect());
        player.ApplyEffect(new PoisonEffect());

        player.ApplyEffect(new BurnEffect());
        player.ApplyEffect(new BurnEffect());

        player.ApplyEffect(new RegenerationEffect());
        player.ApplyEffect(new FreezeEffect());

        for (int i = 1; i <= 6; i++)
        {
            Console.WriteLine($"\nХод {i}");

            player.ProcessTurn();
            player.PrintStatus();
        }
    }
}