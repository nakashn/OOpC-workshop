class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("AA240", 5000);

        Console.WriteLine("Account Number" + account.AccountNumber);

        Console.WriteLine("Initial Balance" + account.Balance);

        account.Deposit(1000);
        Console.WriteLine("RemainingBalance" + account.Balance);



        account.Withdraw(1900);

        Console.WriteLine("RemainingBalance" + account.Balance);



        Car car = new Car("Toyota", 180, 5);

        Console.WriteLine("car details ");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        Motorcycle bike = new Motorcycle("Honda", 120, false);

        Console.WriteLine("Motorcycle");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();


        Printer printer = new Printer();

        printer.Print("Akash");

        printer.Print(100);

        printer.Print("Adhikari", 3);



        NepaliTeacher nepali = new NepaliTeacher("Sagar");

        Console.WriteLine(" Nepali Teacher ");
        Console.WriteLine("Name " + nepali.Name);

        nepali.Teaching();
        nepali.SalaryInfo();

        Console.WriteLine();

        EnglishTeacher english = new EnglishTeacher("AKash");

        Console.WriteLine(" English Teacher ");
        Console.WriteLine("Name: " + english.Name);

        english.Teaching();
        english.SalaryInfo();

        Bike1 bike1 = new Bike1();
        Console.WriteLine("BIKE DETAILS");
        bike1.Display();
        bike1.StartEngine();
        bike1.StopEngine();

        Car1 car1 = new Car1();

        Console.WriteLine("CAR 1 DETAILS ");
        car1.Display();
        car1.StartEngine();
        car1.StopEngine();
    }
}
