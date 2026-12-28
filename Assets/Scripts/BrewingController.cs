using UnityEngine;
using System.Linq;

public class BrewingController : MonoBehaviour
{
    public Recipe[] RecipeMaster;

    private PlayerInventory playerInventory;

    [System.Serializable]
    public class Recipe
    {
        public string Name;
        public Item[] CraftingIngredients;
        public Item CraftedItem;

        public Recipe(Item[] ingredients, Item crafted, string name = "")
        {
            Name = name;
            CraftingIngredients = ingredients;
            CraftedItem = crafted;
        }
    }

    private void Awake()
    {
        playerInventory = FindFirstObjectByType<PlayerInventory>();

        if(playerInventory == null)
        {
            Debug.LogError("PlayerInventory not found.");
        }
    }

    public void Craft()
    {
        Item[] craftingItems = playerInventory.GetCraftingItems();

        for(int i = 0; i < RecipeMaster.Length; i++)
        {
            bool areRecipesMatching = craftingItems
                .Where(x => x != null)
                .OrderBy(x => x.Name)
                .SequenceEqual(
                    RecipeMaster[i].CraftingIngredients
                        .Where(x => x != null)
                        .OrderBy(x => x.Name)
                );

            if(areRecipesMatching)
            {
                playerInventory.CraftItem(RecipeMaster[i].CraftedItem);
                return;
            }
        }

        Debug.LogWarning("Incorrect crafting recipe.");
    }
}
