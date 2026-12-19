using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(PlayerAttack))]
public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory Properties")]
    public Item[] Inventory;
    [ReadOnly] public int currentHotbarSlot;
    [ReadOnly] public bool isMouseOverInventory;

    [Header("References")]
    [SerializeField] private InventoryUI inventoryUI;
    
    private PlayerAttack playerAttack;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
    }

    private void Start()
    {
        inventoryUI.UpdateInventory(Inventory);
    }

    public void OnSetHotbar(InputAction.CallbackContext ctx, int i)
    {
        if(!ctx.performed)
            return;

        if(i < 0 || i > 3)
        {
            Debug.LogError("Incorrect hotbar index.");
            return;
        }

        currentHotbarSlot = i;
        playerAttack.SetEquippedWeapon(Inventory[i]);
        inventoryUI.UpdateHotbarSlot(i);
    }

    public void OnSetHotbar0(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 0);
    public void OnSetHotbar1(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 1);
    public void OnSetHotbar2(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 2);
    public void OnSetHotbar3(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 3);

    public void OnInventory(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            inventoryUI.ToggleInventory();
        }
    }

    public void SwapItems(int id1, int id2)
    {
        Item temp = Inventory[id1];
        Inventory[id1] = Inventory[id2];
        Inventory[id2] = temp;
        playerAttack.SetEquippedWeapon(Inventory[currentHotbarSlot]);
        inventoryUI.UpdateInventory(Inventory);
    }

    public bool AddItem(Item item)
    {
        for(int i = 0; i < Inventory.Length; i++)
        {
            if(Inventory[i] == null)
            {
                Inventory[i] = item;
                inventoryUI.UpdateInventory(Inventory);
                return true;
            }
        }
        return false;
    }
}
