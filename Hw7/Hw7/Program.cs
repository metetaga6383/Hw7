using System;
namespace TransportationCompany
{
    enum FuelType
    {
        Petrol,
        Diesel,
        Electric
    }

    class Vehicle
    {
        public static int Count = 0;

        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public FuelType Fuel { get; set; }

        public Vehicle(string brand, string model, int year, FuelType fuel)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Fuel = fuel;
            Count++;
        }

        public virtual void StartEngine()
        {
            Console.WriteLine($"{Brand} {Model}: Engine started.");
        }

        public string Info()
        {
            return $"{Brand} {Model} ({Year}, {Fuel})";
        }
    }

    class Car : Vehicle
    {
        public Car(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine($"[Car] {Brand} {Model} purrs quietly and is ready to drive.");
        }
    }

    class Truck : Vehicle
    {
        public Truck(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine($"[Truck] {Brand} {Model} heavy engine roars to life!");
        }
    }

    class Motorcycle : Vehicle
    {
        public Motorcycle(string brand, string model, int year, FuelType fuel)
            : base(brand, model, year, fuel)
        {
        }

        public override void StartEngine()
        {
            Console.WriteLine($"[Motorcycle] {Brand} {Model} revs up quickly!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Vehicle[] fleet =
            {
                new Car("Togg", "T10X", 2024, FuelType.Electric),
                new Car("BMW", "118i", 2016, FuelType.Petrol),
                new Truck("Mercedes-Benz", "Actros", 2022, FuelType.Diesel),
                new Motorcycle("Yamaha", "MT-07", 2023, FuelType.Petrol)
            };

            Console.WriteLine("=== Company Fleet ===");
            foreach (Vehicle v in fleet)
            {
                Console.WriteLine(v.Info());
                v.StartEngine();
                Console.WriteLine();
            }

            Console.WriteLine($"Total vehicles created: {Vehicle.Count}");
        }
    }
}