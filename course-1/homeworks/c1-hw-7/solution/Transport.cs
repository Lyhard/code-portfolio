var car = new Car { Model = "Audi" };
car.Accelerate(100);
car.ShowInfo();
car.Move();
var bike = new Bicycle { Model = "Cube" };
bike.Pedal();
bike.ShowInfo();
bike.Move();
class Transport
{
    public string Model { get; set; }
    protected int Speed = 0;
    public void ShowInfo()
    {
        Console.WriteLine($"Model: {Model}, Speed: {Speed} km/h");
    }
    public virtual void Move()
    {
        Console.WriteLine("The transport is moving.");
    }
}
class Car : Transport
{
    public void Accelerate(int value)
    {
        if (Speed + value > 200)
            Console.WriteLine("Speed is too high!");
        else
            Speed += value;
    }
    public override void Move()
    {
        Console.WriteLine("The car drives on the road.");
    }
}
class Bicycle : Transport
{
    public void Pedal()
    {
        Speed += 5;
    }
    public override void Move()
    {
        Console.WriteLine("The bicycle is pedaling.");
    }
}