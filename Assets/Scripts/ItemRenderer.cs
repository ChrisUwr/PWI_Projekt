using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public class ItemRenderer : MonoBehaviour, IInteractable
{
   [SerializeField] private Item item;
    private SpriteRenderer sr;

    private void Awake(){
        sr=GetComponent<SpriteRenderer>();
    }
    private void Start(){
        sr.sprite=item.Icon;
    }
    public void Interact(){
        PlayerInventory playerInventory=FindFirstObjectByType<PlayerInventory>();
        if(playerInventory != null && playerInventory.AddItem(item))
        {
        Destroy(gameObject);
        }
    }
}
