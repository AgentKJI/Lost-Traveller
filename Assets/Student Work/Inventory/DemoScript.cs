using UnityEngine;

public class DemoScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public InventoryManager inventoryManager;
    public ItemScript[] itemsToPickup;

    public void PickUpItem(int id) 
    {
        bool result = inventoryManager.AddItem(itemsToPickup[id]);
        if (result == true)
        {
            Debug.Log("Item added");

        }
        else
        {
            Debug.Log("Inventory is full. Could not add item");
        }
    }

    public void GetSelectedItem() // gets current item that is selected
    {
        ItemScript revievedItem = inventoryManager.GetSelectedItem(false);
        if (revievedItem != null)
        {
            Debug.Log("Selected item is " + revievedItem.name);
        }
        else
        {
            Debug.Log("No item selected");
        }
    }
    public void UseSelectedItem() 
    {
        ItemScript revievedItem = inventoryManager.GetSelectedItem(true);
        if (revievedItem != null)
        {
            Debug.Log("used item is " + revievedItem.name);
        }
        else
        {
            Debug.Log("No item selected");
        }
    }
}
