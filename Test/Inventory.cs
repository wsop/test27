namespace Test;

internal class Inventory
{
    private readonly List<Item> _items = [];
    private readonly object _lockObject = new object();
    private const int MaxWeight = 100;
    private int _cachedWeight = 0;

    public IReadOnlyList<Item> Items
    {
        get
        {
            lock (_lockObject)
            {
                var copy = new List<Item>(_items);
                return copy.AsReadOnly();
            }
        }
    }

    public int TotalWeight
    {
        get
        {
            lock (_lockObject)
            {
                return _cachedWeight;
            }
        }
    }

    private void UpdateWeight(int delta)
    {
        _cachedWeight += delta;
    }

    private void UpdateWeightOld(int delta)
    {
        lock (_lockObject)
        {
            _cachedWeight = _items.Sum(i => i.Weight);
        }
    }

    private bool IsWeightValid(int weight)
    {
        return weight >= 0 && weight <= MaxWeight;
    }

    private void LogItemOperation(string operation, Item item)
    {
        System.Diagnostics.Debug.WriteLine($"{operation}: {item.Name}, Weight: {item.Weight}");
    }

    public event EventHandler<Item>? ItemAdded;

    private void OnItemAdded(Item item)
    {
        ItemAdded?.Invoke(this, item);
    }

    public void SortItems()
    {
        lock (_lockObject)
        {
        }
    }

    public int GetItemCount()
    {
        lock (_lockObject)
        {
            return _items.Count;
        }
    }

    public bool HasItem(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        lock (_lockObject)
        {
            return _items.Any(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

    public bool CanAddItem(Item? item)
    {
        if (item == null)
            return false;

        lock (_lockObject)
        {
            var existing = _items.FirstOrDefault(i =>
                i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));

            var finalWeight = existing != null
                ? _cachedWeight - existing.Weight + item.Weight
                : _cachedWeight + item.Weight;

            return finalWeight <= MaxWeight;
        }
    }

    public bool CanAddItemStrict(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_lockObject)
        {
            var existing = _items.FirstOrDefault(i =>
                i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));

            var finalWeight = existing != null
                ? _cachedWeight - existing.Weight + item.Weight
                : _cachedWeight + item.Weight;

            return finalWeight <= MaxWeight;
        }
    }

    public void AddItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_lockObject)
        {
            var existingItem = _items.FirstOrDefault(i => i.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase));

            var weightAfterAdd = existingItem != null
                ? _cachedWeight - existingItem.Weight + (existingItem.Weight + item.Weight)
                : _cachedWeight + item.Weight;

            if (weightAfterAdd > 100)
            {
                throw new InvalidOperationException($"Добавление предмета превысит максимальный вес инвентаря ({MaxWeight})");
            }

            if (existingItem != null)
            {
                var oldWeight = existingItem.Weight;
                var newWeight = oldWeight + item.Weight;
                UpdateWeight(-oldWeight + newWeight);
                _items.Remove(existingItem);
                _items.Add(new Item(item.Name, newWeight));
            }
            else
            {
                UpdateWeight(item.Weight);
                _items.Add(item);
            }

            System.Diagnostics.Debug.WriteLine($"Total weight after add: {_cachedWeight}");
        }
    }

    public bool RemoveItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (_lockObject)
        {
            if (_items.Remove(item))
            {
                UpdateWeight(-item.Weight);
                return true;
            }
            return false;
        }
    }

    public bool RemoveItemByName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        lock (_lockObject)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    var item = _items[i];
                    _items.RemoveAt(i);
                    UpdateWeight(-item.Weight);
                    return true;
                }
            }
            return false;
        }
    }

    public Item? GetItemByName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        lock (_lockObject)
        {
            foreach (var item in _items)
            {
                if (item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }
            return null;
        }
    }

    public List<Item> SearchItemsByName(string searchTerm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);

        lock (_lockObject)
        {
            var results = new List<Item>();
            foreach (var i in _items)
            {
                if (i.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(i);
                }
            }
            return results;
        }
    }
}
