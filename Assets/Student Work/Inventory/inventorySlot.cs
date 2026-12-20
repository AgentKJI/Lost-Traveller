using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class inventorySlot : MonoBehaviour, IDropHandler
{
    public Image image;
    public Color selectedColor, notSelectedColor;
    public bool isClicked;

    private void Awake()
    {
        Deslect();
    }

    public void Select() // Sets the slot that is selected to a different color
    {
        image.color = selectedColor;

    }
    public void Deslect() // Sets the slot that is not selected back to the original color
    {
        image.color = notSelectedColor;
        isClicked = false;
    }
    
    public void OnDrop(PointerEventData eventData)  //Checks if the slot is empty and if it is then it sets the parent of the item being dragged to this slot
    {
        if (transform.childCount == 0)
        {
            InventoryItem inventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
            inventoryItem.parentAfterDrag = transform; 
        }
    }

 
}
