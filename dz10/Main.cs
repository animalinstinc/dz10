using System;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int n1 = Creator.CreateBuild();
        Building b1 = Creator.GetBuild(n1);
        b1.SetHeight(45);
        b1.SetFloors(15);
        b1.SetFlats(180);
        b1.SetEntrances(3);
        int n2 = Creator.CreateBuild(27.5, 9, 72, 2);
        Building b2 = Creator.GetBuild(n2);
        b1.Print();
        b2.Print();
        Creator.DeleteBuild(n1);
        if (Creator.GetBuild(n1) == null)
        {
            Console.WriteLine("Здание №" + n1 + " удалено");
        }
    }
}