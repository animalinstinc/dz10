using System;

class Building
{
    private static int lastNum = 0;
    private int num;
    private double height;
    private int floors;
    private int flats;
    private int entrances;

    internal Building()
    {
        num = NextNum();
    }

    internal Building(double height, int floors, int flats, int entrances)
    {
        num = NextNum();
        this.height = height;
        this.floors = floors;
        this.flats = flats;
        this.entrances = entrances;
    }

    private static int NextNum()
    {
        lastNum = lastNum + 1;
        return lastNum;
    }

    public int GetNum()
    {
        return num;
    }

    public double GetHeight()
    {
        return height;
    }

    public int GetFloors()
    {
        return floors;
    }

    public int GetFlats()
    {
        return flats;
    }

    public int GetEntrances()
    {
        return entrances;
    }

    public void SetHeight(double h)
    {
        height = h;
    }

    public void SetFloors(int f)
    {
        floors = f;
    }

    public void SetFlats(int f)
    {
        flats = f;
    }

    public void SetEntrances(int e)
    {
        entrances = e;
    }

    public double FloorHeight()
    {
        if (floors == 0)
        {
            return 0;
        }
        return height / floors;
    }

    public int FlatsInEntrance()
    {
        if (entrances == 0)
        {
            return 0;
        }
        return flats / entrances;
    }

    public int FlatsOnFloor()
    {
        if (floors == 0)
        {
            return 0;
        }
        return flats / floors;
    }

    public int FlatsOnFloorInEntrance()
    {
        if (floors == 0 || entrances == 0)
        {
            return 0;
        }
        return flats / (floors * entrances);
    }

    public void Print()
    {
        Console.WriteLine("Здание №" + num);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Этажей: " + floors);
        Console.WriteLine("Квартир: " + flats);
        Console.WriteLine("Подъездов: " + entrances);
        Console.WriteLine("Высота этажа: " + FloorHeight());
        Console.WriteLine("Квартир в подъезде: " + FlatsInEntrance());
        Console.WriteLine("Квартир на этаже: " + FlatsOnFloor());
        Console.WriteLine("Квартир на этаже в подъезде: " + FlatsOnFloorInEntrance());
        Console.WriteLine();
    }
}