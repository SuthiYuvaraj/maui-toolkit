using Syncfusion.Maui.Toolkit.Picker;

namespace Syncfusion.Maui.Toolkit.UnitTest;

public class PickerDisplayMemberTests
{
	[Fact]
	public void GetItemSource_WithSelectorAndPath_UsesSelector()
	{
		var column = new PickerColumn
		{
			ItemsSource = new[] { new Item("First", 10), new Item("Second", 20) },
			DisplayMemberPath = nameof(Item.Name),
			DisplayMemberSelector = item => ((Item)item).Value
		};

		Assert.Equal(new[] { "10", "20" }, PickerLayout.GetItemSource(column));
	}

	[Fact]
	public void GetItemSource_WithNullItemsOrValues_PreservesRowPositions()
	{
		var column = new PickerColumn
		{
			ItemsSource = new Item?[] { null, new(null, 10), new("Third", 20) },
			DisplayMemberSelector = item => ((Item)item).Name
		};

		Assert.Equal(new[] { "", "", "Third" }, PickerLayout.GetItemSource(column));
	}

	[Fact]
	public void GetItemSource_WithoutSelector_UsesLegacyPath()
	{
		var column = new PickerColumn
		{
			ItemsSource = new[] { new Item("First", 10), new Item("Second", 20) },
			DisplayMemberPath = nameof(Item.Name)
		};

		Assert.Equal(new[] { "First", "Second" }, PickerLayout.GetItemSource(column));
	}

	[Fact]
	public void GetItemSource_WithoutSelectorOrPath_UsesItemText()
	{
		var column = new PickerColumn { ItemsSource = new[] { "First", "Second" } };

		Assert.Equal(new[] { "First", "Second" }, PickerLayout.GetItemSource(column));
	}

	sealed record Item(string? Name, int Value);
}
