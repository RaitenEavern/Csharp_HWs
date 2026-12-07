class Program
{
    static void Main()
    {
        // Создаём пул на 3 пули
        ObjectPool<Bullet> bulletPool = new ObjectPool<Bullet>(3);

        Console.WriteLine(bulletPool.AvailableCount); // 3
        Console.WriteLine(bulletPool.ActiveCount); // 0

        // Берём пулю из пула
        Bullet? b1 = bulletPool.Get();
        b1?.Setup(10, 20, 25);

        Console.WriteLine(b1);
        Console.WriteLine(bulletPool.AvailableCount); // 2

        // Берём ещё две пули
        Bullet? b2 = bulletPool.Get();
        b2?.Setup(30, 40, 15);

        Bullet? b3 = bulletPool.Get();
        b3?.Setup(50, 60, 30);

        Console.WriteLine(bulletPool.AvailableCount); // 0

        // Пул исчерпан
        Bullet? b4 = bulletPool.Get();
        Console.WriteLine(b4 == null); // True

        // Возвращаем одну пулю
        if (b1 != null)
        {
            bulletPool.Return(b1);

            Console.WriteLine(bulletPool.AvailableCount); // 1
            Console.WriteLine(b1.IsActive); // False
        }

        // Повторно получаем пулю
        Bullet? reused = bulletPool.Get();

        Console.WriteLine(object.ReferenceEquals(b1, reused)); // True
        Console.WriteLine(reused?.Damage); // 0
        Console.WriteLine(reused?.IsActive); // True

        reused?.Setup(70, 80, 50);
        Console.WriteLine(reused);

        // Возвращаем все пули
        bulletPool.ReturnAll();

        Console.WriteLine(bulletPool.AvailableCount); // 3

        // Создаём пул частиц
        ObjectPool<ParticleEffect> particles =
            new ObjectPool<ParticleEffect>(5);

        ParticleEffect? p = particles.Get();
        p?.Setup("Explosion", 2.5f);

        Console.WriteLine(p);
    }
}

public interface IPoolable
{
    bool IsActive { get; }
    void Activate();
    void Deactivate();
    void Reset();
}

class ObjectPool<T> where T : class, IPoolable, new()
{
    private T[] _objects;
    private int _poolSize;

    public ObjectPool(int size)
    {
        if (size < 1) throw new ArgumentException();
        _poolSize = size;
        _objects = new T[_poolSize];

        for (int i = 0; i < _poolSize; i++)
        {
            _objects[i] = new T();
            _objects[i].Deactivate();
        }
    }

    public T? Get()
    {
        foreach (T element in _objects)
        {
            if (!element.IsActive)
            {
                element.Reset();
                element.Activate();
                return element;
            }
        }
        return null;
    }

    public void Return(T obj)
    {
        foreach (T element in _objects)
        {
            if (object.ReferenceEquals(element, obj))
            {
                obj.Deactivate();
                return;
            }
        }
        throw new ArgumentException();
    }

    public int ActiveCount
    {
        get
        {
            int count = 0;
            foreach (T element in _objects) if (element.IsActive) count++;
                
            return count;
        }
    }

    public int AvailableCount
    {
        get
        {
            return _poolSize - ActiveCount;
        }
    }

    public void ReturnAll()
    {
        foreach (T element in _objects)
        {
            element.Deactivate();
        }
    }
}

public class Bullet : IPoolable
{
    public bool IsActive { get; private set; }
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Damage { get; private set; }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reset()
    {
        X = 0;
        Y = 0;
        Damage = 0;
    }

    public void Setup(float x, float y, float damage)
    {
        X = x;
        Y = y;
        Damage = damage;
    }

    public override string ToString()
    {
        return $"Bullet({X}, {Y}) dmg={Damage} [active={IsActive}]";
    }
}

public class ParticleEffect : IPoolable
{
    public bool IsActive { get; private set; }
    public string EffectName { get; private set; } = "";
    public float Duration { get; private set; }
    public float TimeAlive { get; private set; }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reset()
    {
        EffectName = "";
        Duration = 0;
        TimeAlive = 0;
    }

    public void Setup(string name, float duration)
    {
        EffectName = name;
        Duration = duration;
    }

    public override string ToString()
    {
        return $"Particle '{EffectName}' dur={Duration} alive={TimeAlive} [active={IsActive}]";
    }
}