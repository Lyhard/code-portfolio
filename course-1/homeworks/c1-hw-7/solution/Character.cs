Character[] team =
{
    new Warrior { Name = "Ivan" },
    new Mage { Name = "Maria" },
    new Archer { Name = "Dmitry" }
};
foreach (var c in team)
{
    Console.Write($"{c.Name}: ");
    c.Attack();
}
abstract class Character
{
    public string Name { get; set; }
    public abstract void Attack();
}
class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("The warrior attacks with a sword!");
    }
}
class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("The mage casts a fireball!");
    }
}
class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine("The archer shoots an arrow!");
    }
}