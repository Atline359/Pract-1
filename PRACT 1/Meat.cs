public struct Meat

{
    public double FoodValue { get; private set; }
    public string Name { get; private set; }

    public Meat(double foodValue, string name)
    {
        FoodValue = foodValue;
        Name = name;
    }
}