using System;
using System.IO;
using System.Text.Json;

public class DbList
{
    public Node H { get; private set; }
    public Node T { get; private set; }
    public int Len { get; private set; }

    private Node _cur;

    private Node Get(int i)
    {
        if (i < 0 || i >= Len) throw new IndexOutOfRangeException("Невірний індекс!");

        Node n = H;

        for (int j = 0; j < i; j++)
        {
            n = n.Next;
        }

        return n;
    }

    public Data this[int i]
    {
        get => Get(i).Val;
        set => Get(i).Val = value;
    }

    public void AddFirst(Data v)
    {
        var nn = new Node(v);

        if (Len == 0)
        {
            H = T = nn;
        }
        else
        {
            nn.Next = H;
            H.Prev = nn;
            H = nn;
        }

        Len++;
    }

    public void RmMid()
    {
        if (Len == 0) throw new InvalidOperationException("Список порожній!");

        int m = Len / 2;
        var c = Get(m);

        if (c.Prev != null)
        {
            c.Prev.Next = c.Next;
        }
        else
        {
            H = c.Next;
        }

        if (c.Next != null)
        {
            c.Next.Prev = c.Prev;
        }
        else
        {
            T = c.Prev;
        }

        Len--;
    }

    public Data IterStart()
    {
        _cur = H;

        return _cur?.Val;
    }

    public Data IterNext()
    {
        _cur = _cur?.Next;

        return _cur?.Val;
    }

    public void MinMax(out double min, out double max)
    {
        if (Len == 0) throw new InvalidOperationException("Список порожній!");

        min = H.Val.Grd;
        max = H.Val.Grd;

        for (var i = H.Next; i != null; i = i.Next)
        {
            if (i.Val.Grd < min) min = i.Val.Grd;
            if (i.Val.Grd > max) max = i.Val.Grd;
        }
    }

    public void Search()
    {
        Console.WriteLine("\n--- Результати пошуку ---");

        bool found = false;

        for (var i = H; i != null; i = i.Next)
        {
            var v = i.Val;

            if (v.Sub == Subject.Math && !v.Pass && v.Grd < 60)
            {
                Console.WriteLine(v);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
    }

    public void Print()
    {
        Console.WriteLine($"\nКількість: {Len}");
        Console.WriteLine($"{"Subject",-8} | {"Grade",-8} | {"Passed",-5}");
        Console.WriteLine("-----------------------------");

        for (var i = H; i != null; i = i.Next)
        {
            Console.WriteLine(i.Val);
        }
    }

    public void Save(string path)
    {
        var arr = new Data[Len];

        for (int i = 0; i < Len; i++)
        {
            arr[i] = this[i];
        }

        File.WriteAllText(path, JsonSerializer.Serialize(arr));
    }

    public void Load(string path)
    {
        if (!File.Exists(path)) return;

        var arr = JsonSerializer.Deserialize<Data[]>(File.ReadAllText(path));

        H = T = null;
        Len = 0;

        for (int i = arr.Length - 1; i >= 0; i--)
        {
            AddFirst(arr[i]);
        }
    }
}