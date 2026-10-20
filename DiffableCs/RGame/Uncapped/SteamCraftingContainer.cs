namespace Uncapped;

public class SteamCraftingContainer
{
	public InventoryRecipe Recipe; //Field offset: 0x10
	public List<Amount> Ingredients; //Field offset: 0x28

	public SteamCraftingContainer(InventoryRecipe recipe) { }

}

