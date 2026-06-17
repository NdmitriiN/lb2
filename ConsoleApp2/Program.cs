using System;

class Program
{
    static void Main(string[] args)
    {
        // Создаем объекты
        Точка t1 = new Точка(3, 4);
        ЦветнаяТочка ct = new ЦветнаяТочка(5, 6, "Красный");
        ТрехмернаяТочка t3d = new ТрехмернаяТочка(7, 8, 9);

        // Массив для хранения объектов (полиморфизм)
        Точка[] точки = { t1, ct, t3d };

        // Вызываем методы в цикле
        Console.WriteLine("=== Демонстрация наследования ===\n");
        foreach (var точка in точки)
        {
            точка.Показать();
            точка.Нарисовать();
            Console.WriteLine("-----------------------------");
        }

        Console.ReadKey();
    }
}

// ===================== БАЗОВЫЙ КЛАСС =====================
class Точка
{
    public double X { get; set; }
    public double Y { get; set; }

    // Конструктор
    public Точка(double x, double y)
    {
        X = x;
        Y = y;
    }

    // Методы
    public virtual void Показать()
    {
        Console.WriteLine($"Точка: X = {X}, Y = {Y}");
    }

    public virtual void Нарисовать()
    {
        Console.WriteLine("Рисуем точку");
    }
}

// ===================== ПРОИЗВОДНЫЙ КЛАСС 1 =====================
class ЦветнаяТочка : Точка
{
    public string Цвет { get; set; }

    public ЦветнаяТочка(double x, double y, string цвет) : base(x, y)
    {
        Цвет = цвет;
    }

    // Переопределение методов
    public override void Показать()
    {
        Console.WriteLine($"Цветная точка: X = {X}, Y = {Y}, Цвет = {Цвет}");
    }

    public override void Нарисовать()
    {
        Console.WriteLine($"Рисуем {Цвет} точку");
    }
}

// ===================== ПРОИЗВОДНЫЙ КЛАСС 2 =====================
class ТрехмернаяТочка : Точка
{
    public double Z { get; set; }

    public ТрехмернаяТочка(double x, double y, double z) : base(x, y)
    {
        Z = z;
    }

    // Переопределение методов
    public override void Показать()
    {
        Console.WriteLine($"Трехмерная точка: X = {X}, Y = {Y}, Z = {Z}");
    }

    public override void Нарисовать()
    {
        Console.WriteLine($"Координаты точки {X}, {Y}, {Z}");
    }
}
