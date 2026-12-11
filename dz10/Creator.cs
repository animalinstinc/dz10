using System;
using System.Collections;

class Creator
{
    private static Hashtable buildings = new Hashtable();

    private Creator()
    {
    }

    public static int CreateBuild()
    {
        Building b = new Building();
        buildings.Add(b.GetNum(), b);
        return b.GetNum();
    }

    public static int CreateBuild(double height, int floors, int flats, int entrances)
    {
        Building b = new Building(height, floors, flats, entrances);
        buildings.Add(b.GetNum(), b);
        return b.GetNum();
    }

    public static Building GetBuild(int num)
    {
        return (Building)buildings[num];
    }

    public static bool DeleteBuild(int num)
    {
        if (!buildings.ContainsKey(num))
        {
            return false;
        }
        buildings.Remove(num);
        return true;
    }
}