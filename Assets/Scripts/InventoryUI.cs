using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField] private GameObject hotbar;
    [SerializeField] private GameObject[] inventoryRows;
    [SerializeField] private DynamicInventorySlot[] inventorySlots;
    [SerializeField] private RectTransform hotbarSlotRect;
    [SerializeField] private bool isInventoryOpen;

    [Header("Brewing")]
    [SerializeField] private GameObject brewingMenu;
    [SerializeField] private bool isBrewingOpen;

    private RectTransform[] slotRectTransforms;

    private void Awake()
    {
        slotRectTransforms = new RectTransform[inventorySlots.Length];
        for(int i = 0; i < inventorySlots.Length; i++)
        {
            slotRectTransforms[i] = inventorySlots[i].GetComponent<RectTransform>();
        }
    }

    public int GetOverlappingSlotId(RectTransform targetSlot)
    {
        Rect targetRect = Utils.GetScreenRect(targetSlot);
        for(int i = 0; i < slotRectTransforms.Length; i++)
        {
            if(slotRectTransforms[i] != targetSlot && slotRectTransforms[i].gameObject.activeInHierarchy)
            {
                Rect currRect = Utils.GetScreenRect(slotRectTransforms[i]);
                if(targetRect.Overlaps(currRect))
                {
                    return i;
                }
            }
        }
        return -1;
    }

    public void UpdateHotbarSlot(int i)
    {
        if(i < 0 || i > inventorySlots.Length - 1)
        {
            Debug.LogError("Incorrect hotbar index.");
            return;
        }

        hotbarSlotRect.position = inventorySlots[i].GetComponent<RectTransform>().position;
    }

    public void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        ToggleInventoryRows(isInventoryOpen);
    }

    public void ToggleBrewing()
    {
        isBrewingOpen = !isBrewingOpen;
        brewingMenu.SetActive(isBrewingOpen);
    }

    private void ToggleInventoryRows(bool toggle)
    {
        foreach(GameObject row in inventoryRows)
        {
            row.SetActive(toggle);
        }
    }

    public void UpdateInventory(Item[] items)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                inventorySlots[i].UpdateSlotItem(null);
            }
            else if (items[i] is Potion potion)
            {
                inventorySlots[i].UpdateSlotItem(potion.Icon, potion.SecondaryIcon, potion.Color);
            }
            else
            {
                inventorySlots[i].UpdateSlotItem(items[i].Icon);
            }
        }
    }
}
