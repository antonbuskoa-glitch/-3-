class Road
{
    public string name { get; set; }
    public double dowzhna { get; set; }     
    public double shirana { get; set; }      
    public int smug { get; set; }       
    public int traffic { get; set; }
    public Road(string name, double length, double width, int lanes)
    {
        name = name;
        dowzhna = length;
        shirana = width;
        smug = lanes;
        traffic = 0;
    }
    public void ShowStatus()
    {
        Console.WriteLine($"{name}: {smug} смуг, довжина {dowzhna}м, поточний трафік {traffic}%");
    }
}
interface IDriveable
{
    void Move(Road road); 
    void Stop();   
}
abstract class Vehicle : IDriveable
{
    public string type { get; set; }  
    public double speed { get; set; } 
    public double size { get; set; }  

    protected Vehicle(string type, double speed, double size)
    {
        type = type;
        speed = speed;
        size = size;
    }
    public virtual void Move(Road road)
    {
        Console.WriteLine($"{type} рухається по {road.name} зі швидкістю {speed} км/год");
        road.traffic += 5; // імітація впливу транспорту на трафік
        if (road.traffic > 100) road.traffic = 100;
    }
    public virtual void Stop()
    {
        Console.WriteLine($"{type} зупинився");
    }
}
class Car : Vehicle
{
    public Car(double speed, double size) : base("автомобіль", speed, size) { }
}
class Truck : Vehicle
{
    public Truck(double speed, double size) : base("вантажівка", speed, size) { }
}
class Bus : Vehicle
{
    public Bus(double speed, double size) : base("автобус", speed, size) { }
}
class TrafficSimulator
{
    private List<Vehicle> vehicles = new List<Vehicle>();
    private List<Road> roads = new List<Road>();

    public void AddVehicle(Vehicle v) => vehicles.Add(v);
    public void AddRoad(Road r) => roads.Add(r);

    public void SimulateStep()
    {
        Console.WriteLine("\n--- симуляція кроку ---");
        foreach (var road in roads)
        {
            road.ShowStatus();
        }

        foreach (var v in vehicles)
        {
            var road = roads[new Random().Next(roads.Count)];
            v.Move(road);
        }

        Console.WriteLine("--- кінець кроку ---\n");
    }
}
class Program
{
    static void Main()
    {
        Road mainStreet = new Road("головна вулиця", 500, 20, 3);
        Road sideStreet = new Road("бічна вулиця", 300, 10, 1);
        Car car1 = new Car(60, 4);
        Truck truck1 = new Truck(40, 8);
        Bus bus1 = new Bus(50, 10);
        TrafficSimulator simulator = new TrafficSimulator();
        simulator.AddRoad(mainStreet);
        simulator.AddRoad(sideStreet);
        simulator.AddVehicle(car1);
        simulator.AddVehicle(truck1);
        simulator.AddVehicle(bus1);
        simulator.SimulateStep();
        simulator.SimulateStep();
    }
}
