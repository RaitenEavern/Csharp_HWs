using System;
using System.Collections.Generic;

interface IEntity : IEntityVisitor
{
    string Name { get; }
    int HP { get; set; }

    void InteractWith(IEnvironmentObject obj);
}

interface IEnvironmentObject
{
    void Accept(IEntity entity);
}

interface IEntityVisitor
{
    void Visit(Chest chest);
    void Visit(Trap trap);
    void Visit(Campfire campfire);
}

class Chest : IEnvironmentObject
{
    public int Gold = 100;
    public bool IsOpened = false;

    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

class Trap : IEnvironmentObject
{
    public int Damage = 20;
    public bool IsActive = true;

    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

class Campfire : IEnvironmentObject
{
    public bool IsBurning = true;

    public void Accept(IEntity entity)
    {
        entity.Visit(this);
    }
}

class Player : IEntity
{
    public string Name { get; } = "Игрок";
    public int HP { get; set; } = 100;
    public int Gold = 0;

    public void InteractWith(IEnvironmentObject obj)
    {
        obj.Accept(this);
    }

    public void Visit(Chest chest)
    {
        if (!chest.IsOpened)
        {
            Gold += chest.Gold;
            chest.Gold = 0;
            chest.IsOpened = true;

            Console.WriteLine($"{Name} открыл сундук");
            Console.WriteLine($"Золото игрока: {Gold}");
        }
        else
        {
            Console.WriteLine("Сундук уже открыт");
        }
    }

    public void Visit(Trap trap)
    {
        if (trap.IsActive)
        {
            trap.IsActive = false;
            Console.WriteLine($"{Name} обезвредил ловушку");
        }
        else
        {
            Console.WriteLine("Ловушка уже обезврежена");
        }
    }

    public void Visit(Campfire campfire)
    {
        campfire.IsBurning = true;

        Console.WriteLine($"{Name} разжёг костёр");
    }
}

class Enemy : IEntity
{
    public string Name { get; } = "Враг";
    public int HP { get; set; } = 100;

    public void InteractWith(IEnvironmentObject obj)
    {
        obj.Accept(this);
    }

    public void Visit(Chest chest)
    {
        Console.WriteLine($"{Name} атакует сундук");
    }

    public void Visit(Trap trap)
    {
        if (trap.IsActive)
        {
            HP = Math.Max(0, HP - trap.Damage);

            Console.WriteLine($"{Name} попал в ловушку");
        }
        else
        {
            Console.WriteLine("Ловушка обезврежена");
        }
    }

    public void Visit(Campfire campfire)
    {
        campfire.IsBurning = false;

        Console.WriteLine($"{Name} потушил костёр");
    }
}

class Ally : IEntity
{
    public string Name { get; } = "Союзник";
    public int HP { get; set; } = 100;

    public void InteractWith(IEnvironmentObject obj)
    {
        obj.Accept(this);
    }

    public void Visit(Chest chest)
    {
        Console.WriteLine($"{Name} игнорирует сундук");
    }

    public void Visit(Trap trap)
    {
        if (trap.IsActive)
        {
            HP = Math.Max(0, HP - trap.Damage);

            Console.WriteLine($"{Name} попал в ловушку");
        }
        else
        {
            Console.WriteLine("Ловушка обезврежена");
        }
    }

    public void Visit(Campfire campfire)
    {
        if (campfire.IsBurning)
        {
            HP = Math.Min(100, HP + 10);

            Console.WriteLine($"{Name} восстановил здоровье");
        }
        else
        {
            Console.WriteLine("Костёр не горит");
        }
    }
}

class Program
{
    static void Main()
    {
        List<IEntity> entities = new List<IEntity>()
        {
            new Ally(),
            new Enemy(),
            new Player()
        };

        List<IEnvironmentObject> objects =
            new List<IEnvironmentObject>()
        {
            new Chest(),
            new Trap(),
            new Campfire()
        };

        foreach (IEntity entity in entities)
        {
            Console.WriteLine($"\nСущность: {entity.Name}");

            foreach (IEnvironmentObject obj in objects)
            {
                entity.InteractWith(obj);
            }

            Console.WriteLine($"Здоровье: {entity.HP}");
        }
    }
}