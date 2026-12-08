
using System;

class Bike1 : Vehicle1
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped");
    }
}
