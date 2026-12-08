
class Vehicle
{

    public string Brand {
        get;
        set;
     }
    public int Speed {
        get; 
        set; 
    }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand " + Brand);
        Console.WriteLine("Speed" + Speed);
    }

    public void Start()
    {
        Console.WriteLine(Brand + " starting");
    }

    public void Stop()
    {
        Console.WriteLine(Brand + " stopping");
    }
}
