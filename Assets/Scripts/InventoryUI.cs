using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject hotbar;
    [SerializeField] private GameObject[] inventoryRows;
    [SerializeField] private DynamicInventorySlot[] slotIcons;
    private RectTransform[] slotRectTransforms;
    [SerializeField] private RectTransform hotbarSlotRect;
    [SerializeField] private bool isInventoryOpen;

    private void Awake()
    {
        slotRectTransforms = new RectTransform[slotIcons.Length];
        for(int i = 0; i < slotIcons.Length; i++)
        {
            slotRectTransforms[i] = slotIcons[i].GetComponent<RectTransform>();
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
        if(i < 0 || i > slotIcons.Length - 1)
        {
            Debug.LogError("Incorrect hotbar index.");
            return;
        }

        hotbarSlotRect.position = slotIcons[i].GetComponent<RectTransform>().position;
    }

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

    public void UpdateInventory(Item[] items)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == null)
            {
                slotIcons[i].UpdateSlotItem(null);
            }
            else if (items[i] is Potion potion)
            {
                slotIcons[i].UpdateSlotItem(potion.Icon, potion.SecondaryIcon, potion.Color);
            }
            else
            {
                slotIcons[i].UpdateSlotItem(items[i].Icon);
            }
        }
    }
}
