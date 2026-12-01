
using System;
using System.Collections.Generic;

class DamageProcessor
{
    private List<Func<float, float>> modifiers = new List<Func<float, float>>();

    public void AddModifier(Func<float, float> modifier)
    {
        modifiers.Add(modifier);
    }

    public void RemoveLastModifier()
    {
        if (modifiers.Count > 0)
        {
            modifiers.RemoveAt(modifiers.Count - 1);
        }
    }

    public float Process(float baseDamage)
    {
        foreach (Func<float, float> modifier in modifiers)
        {
            baseDamage = modifier(baseDamage);
        }

        return baseDamage;
    }
}

class Program
{
    static void Main()
    {
        DamageProcessor processor = new DamageProcessor();

        processor.AddModifier(dmg => dmg * 2.0f);
        processor.AddModifier(dmg => dmg - 10.0f);
        processor.AddModifier(dmg => Math.Max(1.0f, dmg * 0.5f));

        Console.WriteLine(processor.Process(30.0f));

        processor.RemoveLastModifier();

        Console.WriteLine(processor.Process(30.0f));
    }
}
