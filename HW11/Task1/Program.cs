class Program
{
    static void Main()
    {
        // Проверяем конструкторы
        MyList<int> empty = new MyList<int>();
        PrintList("Default constructor", empty);

        MyList<int> custom = new MyList<int>(8);
        PrintList("Custom capacity", custom);

        // Конструктор с заполнением
        MyList<int> health = new MyList<int>(5, 100);
        PrintList("Filled constructor", health);

        // Проверяем индексатор
        health[2] = 75;
        PrintList("Indexer", health);

        // Добавляем элемент
        health.Add(50);
        PrintList("Add(50)", health);

        // Вставляем элемент
        health.Insert(0, 200);
        PrintList("Insert(0, 200)", health);

        // Удаляем элемент
        health.Erase(3);
        PrintList("Erase(3)", health);

        // Проверяем поиск элементов
        Console.WriteLine($"Contains(100): {health.Contains(100)}");
        Console.WriteLine($"Contains(999): {health.Contains(999)}");

        Console.WriteLine($"IndexOf(50): {health.IndexOf(50)}");
        Console.WriteLine($"IndexOf(999): {health.IndexOf(999)}");

        // Фильтруем список
        MyList<int> wounded = health.Filter(hp => hp < 100);
        PrintList("Filter(hp < 100)", wounded);

        // Разворачиваем список
        health.Reverse();
        PrintList("Reverse()", health);

        // Увеличиваем вместимость
        health.Capacity = 12;
        PrintList("Capacity = 12", health);

        // Уменьшаем вместимость
        health.Capacity = 3;
        PrintList("Capacity = 3", health);

        // Очищаем список
        health.Clear();
        PrintList("Clear()", health);

        // Проверяем добавление при нулевой вместимости
        MyList<int> zero = new MyList<int>(0, 100);
        zero.Add(10);
        PrintList("Add to zero capacity", zero);
    }

    static void PrintList<T>(string name, MyList<T> list)
    {
        Console.Write($"{name}: [");

        for (int i = 0; i < list.Size; i++)
        {
            Console.Write(list[i]);

            if (i < list.Size - 1) Console.Write(", ");
        }

        Console.WriteLine("]");
        Console.WriteLine($"Size = {list.Size}, Capacity = {list.Capacity}");
        Console.WriteLine();
    }
}

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList()
    {
        _buffer = new T[4];
        _capacity = 4;
        _size = 0;
    }

    public MyList(int capacity)
    {
        if (capacity < 1) throw new ArgumentException("Capacity is incorrect");
        _buffer = new T[capacity];
        _capacity = capacity;
        _size = 0;
    }

    public MyList(int count, T defaultValue)
    {
        if (count < 0) throw new ArgumentException();

        _buffer = new T[count];

        for (int i = 0; i < count; i++)
        {
            _buffer[i] = defaultValue;
        }
        _capacity = count;
        _size = count;
    }
    
    public int Size
    {
        get
        {
             return _size;
        }
    }
    
    public int Capacity
    {
        get
        {
            return _capacity;
        }
        set
        {
            if (value < 1) throw new ArgumentException();
            T[] newBuffer = new T[value];

            int count = Math.Min(value, _size);
            for (int i = 0; i < count; i++) newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = value;
            _size = count;
        }
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size) throw new IndexOutOfRangeException();
            return _buffer[index];
        }
        set
        {
            if (index < 0 || index >= _size) throw new IndexOutOfRangeException();
            _buffer[index] = value;
        }
    }
    
    public void Add(T element)
    {
        if (_capacity == 0) Capacity = 4;
        if (_size == _capacity) Capacity = _capacity * 2;
        _buffer[_size] = element;
        _size++;
    }
    
    public void Insert(int index, T element)
    {
        if (index < 0 || index > _size) throw new IndexOutOfRangeException();
        if (_capacity == 0) Capacity = 4;
        if (_size == _capacity) Capacity = _capacity * 2;

        for (int i = _size; i > index; i--)
        {
            _buffer[i] = _buffer[i - 1];
        }
        _buffer[index] = element;
        _size++;
        
    }

    public void Erase(int index)
    {
        if (index < 0 || index >= _size) throw new IndexOutOfRangeException();

        for (int i = index; i < (_size - 1); i++)
        {
            _buffer[i] = _buffer[i + 1];
        }
        _size--;
        _buffer[_size] = default;
    }

    public bool Contains(T element)
    {
        return IndexOf(element) != -1;
    }

    public int IndexOf(T element)
    {
        for (int i = 0; i < _size; i++)
        {
            if (object.Equals(element, _buffer[i])) return i;
        }
        return -1;
    }

    public void Clear()
    {
        _size = 0;
        _capacity = 4;
        _buffer = new T[_capacity];
    }

    public void Reverse()
    {
        for (int i = 0; i < (_size / 2); i++)
        {
            (_buffer[i], _buffer[_size - i - 1]) = (_buffer[_size - i - 1], _buffer[i]);
        }
    }

    public MyList<T> Filter(Predicate<T> condition)
    {
        MyList<T> list = new MyList<T>();
        for (int i = 0; i < _size; i++)
        {
            if (condition(_buffer[i])) list.Add(_buffer[i]);
        }
        return list;
    }
}
