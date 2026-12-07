var kettle = new Kettle();
kettle.Name = "Redmond";
kettle.TurnOn();
kettle.Boil();
kettle.Beep();
var toaster = new Toaster();
toaster.Name = "Philips";
toaster.TurnOn();
toaster.Toast();
toaster.Beep();
class Device
{
    public string Name { get; set; }
    public void TurnOn()
    {
        Console.WriteLine("The device is turned on.");
    }
    public virtual void Beep()
    {
        Console.WriteLine("The device beeps.");
    }
}
class Kettle : Device
{
    public void Boil()
    {
        Console.WriteLine("The kettle boils water.");
    }
    public override void Beep()
    {
        Console.WriteLine("The kettle beeped: beep-beep!");
    }
}
class Toaster : Device
{
    public void Toast()
    {
        Console.WriteLine("The toaster toasts bread.");
    }
    public override void Beep()
    {
        Console.WriteLine("The toaster beeped: ding!");
    }
}