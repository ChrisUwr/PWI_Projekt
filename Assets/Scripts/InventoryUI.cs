using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject hotbar;
    [SerializeField] private GameObject[] inventoryRows;
    [SerializeField] private Image[] slotIcons;
    [SerializeField] private bool isInventoryOpen;

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        ToggleInventoryRows(isInventoryOpen);
    }

    private void ToggleInventoryRows(bool toggle)
    {
        foreach(GameObject row in inventoryRows)
        {
            row.SetActive(toggle);
        }
    }

    private void UpdateInventory(Item[] items)
    {
        for(int i = 0; i < items.Length; i++)
        {
            if(items[i] != null && items[i].Icon != null)
            {
                slotIcons[i].sprite = items[i].Icon;
            }
        }
    }
    public void RefreshUI(Item[] items){
        UpdateInventory(items);
        
    }
}
