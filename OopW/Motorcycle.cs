
using System;

class Motorcycle : Vehicle
{
    public bool HasSidecar {
        get;
        set; }

    public Motorcycle(string brand, int speed, bool hasSidecar)
        : base(brand, speed)
    {
        HasSidecar = hasSidecar;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("VehicleType: Motorcycle");
        base.DisplayInfo();
        Console.WriteLine("Has Sidecar:" + HasSidecar);
    }
}
