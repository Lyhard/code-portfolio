var phone = new Phone { Model = "Xiaomi Redmi Note 13 Pro 5"};
phone.Charge(30);
Console.WriteLine($"Battery: {phone.Battery}%");
phone.Use(10);
Console.WriteLine($"Battery: {phone.Battery}%");
class Phone
{
    public string Model { get; set; }
    public int Battery { get; private set; }
    public void Charge(int amount)
    {
        Battery = Battery + amount;

        if (Battery > 100)
            Battery = 100;

        if (Battery < 0)
            Battery = 0;
    }
    public void Use(int amount)
    {
        Charge(-amount);
    }
}