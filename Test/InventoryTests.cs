using Xunit;

namespace Test;

public class InventoryTests
{
    [Fact]
    public void AddItem_ShouldAddItem_WhenWeightIsWithinLimit()
    {
        var inventory = new Inventory();
        var item = new Item("Меч", 10);
        inventory.AddItem(item);
        Assert.Single(inventory.Items);
        Assert.Equal(10, inventory.TotalWeight);
    }

    [Fact]
    public void TestAddItemExceedsWeight()
    {
        var inventory = new Inventory();
        Assert.Throws<InvalidOperationException>(() => inventory.AddItem(new Item("Тяжелый предмет", 101)));
        inventory.AddItem(new Item("Предмет 1", 60));
        Assert.Throws<InvalidOperationException>(() => inventory.AddItem(new Item("Предмет 2", 50)));
    }

    [Fact]
    public void AddItem_ShouldSumWeights_WhenAddingDuplicateItem()
    {
        var inventory = new Inventory();
        var item1 = new Item("Меч", 20);
        var item2 = new Item("Меч", 30);

        inventory.AddItem(item1);
        inventory.AddItem(item2);

        Assert.Single(inventory.Items);
        Assert.Equal(50, inventory.Items[0].Weight);
        Assert.Equal(50, inventory.TotalWeight);
    }

    [Fact]
    public void AddItem_HandlesDuplicatesAndWeightLimits()
    {
        var inventory = new Inventory();
        var item1 = new Item("Меч", 20);
        var item2 = new Item("меч", 30);

        inventory.AddItem(item1);
        inventory.AddItem(item2);

        Assert.Single(inventory.Items);
        Assert.Equal(50, inventory.Items[0].Weight);
        Assert.Equal(50, inventory.TotalWeight);

        Assert.Throws<InvalidOperationException>(() => inventory.AddItem(new Item("Меч", 60)));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveItem_WhenItemExists()
    {
        var inventory = new Inventory();
        var item = new Item("Меч", 10);
        inventory.AddItem(item);

        var result = inventory.RemoveItem(item);

        Assert.True(result);
        Assert.Empty(inventory.Items);
        Assert.Equal(0, inventory.TotalWeight);
    }

    [Fact]
    public void remove_item_when_not_exists()
    {
        var inventory = new Inventory();
        var item = new Item("Меч", 10);
        Assert.False(inventory.RemoveItem(item));
        Assert.False(inventory.RemoveItemByName("Несуществующий предмет"));
    }

    [Fact]
    public void RemoveItemByName_RemovesItemCorrectly()
    {
        var inventory = new Inventory();
        var item = new Item("Меч", 10);
        inventory.AddItem(item);

        Assert.True(inventory.RemoveItemByName("Меч"));
        Assert.Empty(inventory.Items);
        Assert.Equal(0, inventory.TotalWeight);
    }

    [Fact]
    public void SearchItemsByName_FindsItemsCaseInsensitive()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Стальной меч", 10));
        inventory.AddItem(new Item("Деревянный щит", 5));
        inventory.AddItem(new Item("Железный меч", 12));

        var results = inventory.SearchItemsByName("меч");
        Assert.Equal(2, results.Count);
        Assert.All(results, item => Assert.Contains("меч", item.Name, StringComparison.OrdinalIgnoreCase));

        var upperResults = inventory.SearchItemsByName("МЕЧ");
        Assert.Equal(2, upperResults.Count);

        var noMatches = inventory.SearchItemsByName("Лук");
        Assert.Empty(noMatches);
    }

    [Fact]
    public void TotalWeight_ShouldCalculateCorrectly_WithMultipleItems()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Предмет 1", 20));
        inventory.AddItem(new Item("Предмет 2", 30));
        inventory.AddItem(new Item("Предмет 3", 15));

        Assert.Equal(65, inventory.TotalWeight);
    }

    [Fact]
    public void Items_ReturnsReadOnlyCollection()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Меч", 10));

        var items = inventory.Items;
        Assert.IsAssignableFrom<IReadOnlyList<Item>>(items);

        var initialCount = items.Count;
        inventory.AddItem(new Item("Щит", 5));
        Assert.True(items.Count >= initialCount || inventory.Items.Count > initialCount);
    }

    [Fact]
    public void CanAddItem_ChecksWeightLimit()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Предмет", 60));
        Assert.True(inventory.CanAddItem(new Item("Легкий", 30)));
        Assert.False(inventory.CanAddItem(new Item("Тяжелый", 50)));
        Assert.False(inventory.CanAddItem(null));
    }

    [Fact]
    public void GetItemByName_ReturnsCorrectItem()
    {
        var inventory = new Inventory();
        var item = new Item("Меч", 10);
        inventory.AddItem(item);

        var found = inventory.GetItemByName("Меч");
        Assert.NotNull(found);
        Assert.Equal("Меч", found.Name);
        Assert.Equal(10, found.Weight);

        var notFound = inventory.GetItemByName("Щит");
        Assert.Null(notFound);
    }

    [Fact]
    public void test_basic_add()
    {
        var inv = new Inventory();
        inv.AddItem(new Item("Тест", 5));
        Assert.Equal(5, inv.TotalWeight);
    }

    [Fact]
    public void AddItemWorks()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Меч", 10));
        Assert.True(inventory.Items.Count == 1);
    }

    [Fact]
    public void GetItemCount_ReturnsCorrectCount()
    {
        var inv = new Inventory();
        Assert.Equal(0, inv.GetItemCount());
        inv.AddItem(new Item("Меч", 10));
        Assert.Equal(1, inv.GetItemCount());
    }

    [Fact]
    public void HasItem_ChecksExistence()
    {
        var inventory = new Inventory();
        inventory.AddItem(new Item("Меч", 10));
        Assert.True(inventory.HasItem("Меч"));
        Assert.False(inventory.HasItem("Щит"));
    }

    [Fact]
    public async Task AddItem_ShouldBeThreadSafe()
    {
        var inventory = new Inventory();
        var tasks = new List<Task>();

        for (int i = 0; i < 10; i++)
        {
            int index = i;
            tasks.Add(Task.Run(() =>
            {
                var item = new Item($"Предмет {index}", 5);
                inventory.AddItem(item);
            }));
        }

        await Task.WhenAll(tasks);

        Assert.Equal(10, inventory.Items.Count);
        Assert.Equal(50, inventory.TotalWeight);
    }

    [Fact]
    public async Task RemoveItem_ShouldBeThreadSafe()
    {
        var inventory = new Inventory();
        var items = new List<Item>();
        for (int i = 0; i < 10; i++)
        {
            var item = new Item($"Предмет {i}", 5);
            items.Add(item);
            inventory.AddItem(item);
        }

        var tasks = items.Select(item => Task.Run(() => inventory.RemoveItem(item))).ToArray();
        await Task.WhenAll(tasks);

        Assert.Empty(inventory.Items);
        Assert.Equal(0, inventory.TotalWeight);
    }
}

