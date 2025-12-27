namespace Test;

internal record Item
{
    public string Name { get; init; }
    public int Weight { get; init; }

    public Item(string name, int weight)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (weight <= 0)
            throw new ArgumentException("Вес должен быть положительным числом", nameof(weight));

        Name = name;
        Weight = weight;
    }
}
