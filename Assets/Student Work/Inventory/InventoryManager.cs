using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    public int maxStackedItems = 20;
    public inventorySlot[] inventorySlots;
    public GameObject InventoryitemPrefab;
    public GameObject selectedItem;
    public string selectedItemName;
    [SerializeField] Transform playerHand;
    bool CarriedOutButton = false;
    [SerializeField] GameObject Bow;

    public GameObject currentlyEquipedItem;


    [SerializeField] int selctedSlot = -1;


    private void Awake()
    {

        instance = this;
    }   

    private void Start()
    {
        ChangeSelectedSlot(0);
    }
    private void Update()
    {

    }

    public void setToSlot1(InputAction.CallbackContext ctx)
    {
        if (selctedSlot < 0 || selctedSlot >= inventorySlots.Length)
        {
            return;
        }
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)   // this is to prevent the code from running multiple times when the button is held down or pressed multiple times
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(0);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                    { 
                        if (playerHand.childCount > 0)
                        {
                            Destroy(playerHand.GetChild(0).gameObject);
                        }
                    }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item

                    {
                    selectedItemName = CurrentselectedItem.name;
                    Debug.Log("Selected item is " + CurrentselectedItem.name);

                    if (CurrentselectedItem.prefab != null)
                    {
                        selectedItem = CurrentselectedItem.prefab;
                        selectedItemName = CurrentselectedItem.name;

                        Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;
                        
                        GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                        equippedItem.transform.SetParent(playerHand);
                        equippedItem.transform.localPosition = Vector3.zero;
                        equippedItem.transform.localRotation = Quaternion.identity;
                        Debug.Log("Equipped item is " + CurrentselectedItem.name);

                        currentlyEquipedItem = equippedItem;
                        // what you were doing is instantiating the item and then setting it to the currently equipped item, but you need to set the
                        // currently equipped item to the instantiated item, not the prefab, because the prefab is just a template and doesn't exist in the scene,
                        // so you need to set the currently equipped item to the instantiated item, which is the one that exists in the scene and can be interacted with.

                        //this could be streamlined by just setting the currently equipped item to the instantiated item, and then you can use the currently
                        //equipped item to interact with it, instead of having to get the item from the inventory again.


                    }
                }

            }
            else
            {
                Debug.Log("Slot 2 selected already Performed");
            }
        }
    }
    public void setToSlot2(InputAction.CallbackContext ctx)
    {
        if (selctedSlot < 0 || selctedSlot >= inventorySlots.Length)
        {
            return;
        }
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(1);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                {
                    selectedItemName = CurrentselectedItem.name;
                    Debug.Log("Selected item is " + CurrentselectedItem.name);
                    if (CurrentselectedItem.prefab != null)
                    {
                        selectedItemName = CurrentselectedItem.name;
                        Debug.Log("Selected item is " + CurrentselectedItem.name);

                        if (CurrentselectedItem.prefab != null)
                        {
                            selectedItem = CurrentselectedItem.prefab;
                            selectedItemName = CurrentselectedItem.name;

                            Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                            GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                            equippedItem.transform.SetParent(playerHand);
                            equippedItem.transform.localPosition = Vector3.zero;
                            equippedItem.transform.localRotation = Quaternion.identity;
                            Debug.Log("Equipped item is " + CurrentselectedItem.name);

                            currentlyEquipedItem = equippedItem;
                        }
                    }
                }

            }
            else
            {
                Debug.Log("Slot 2 selected already Performed");
            }
        }
    }
    public void setToSlot3(InputAction.CallbackContext ctx)
    {

        if (ctx.performed)
        {
            if (ctx.performed)
            {
                if (inventorySlots[selctedSlot].isClicked == false)
                {
                    inventorySlots[selctedSlot].isClicked = true;

                    ChangeSelectedSlot(2);
                    ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                    if (CurrentselectedItem == null)
                    {
                        if (playerHand.childCount > 0)
                        {
                            Destroy(playerHand.GetChild(0).gameObject);
                        }
                        selectedItemName = "";
                        selectedItem = null;
                        return;
                    }
                    if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                    {
                        if (playerHand.childCount > 0)
                        {
                            Destroy(playerHand.GetChild(0).gameObject);
                        }
                    }
                    if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                    {
                        {
                            selectedItemName = CurrentselectedItem.name;
                            Debug.Log("Selected item is " + CurrentselectedItem.name);

                            if (CurrentselectedItem.prefab != null)
                            {
                                selectedItem = CurrentselectedItem.prefab;
                                selectedItemName = CurrentselectedItem.name;

                                Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                                GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                                equippedItem.transform.SetParent(playerHand);
                                equippedItem.transform.localPosition = Vector3.zero;
                                equippedItem.transform.localRotation = Quaternion.identity;
                                Debug.Log("Equipped item is " + CurrentselectedItem.name);

                                currentlyEquipedItem = equippedItem;
                            }
                        }
                    }

                }
                else
                {
                    Debug.Log("Slot 2 selected already Performed");
                }
            }
        }
    }
     public void setToSlot4(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(3);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                {
                    {
                        selectedItemName = CurrentselectedItem.name;
                        Debug.Log("Selected item is " + CurrentselectedItem.name);

                        if (CurrentselectedItem.prefab != null)
                        {
                            selectedItem = CurrentselectedItem.prefab;
                            selectedItemName = CurrentselectedItem.name;

                            Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                            GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                            equippedItem.transform.SetParent(playerHand);
                            equippedItem.transform.localPosition = Vector3.zero;
                            equippedItem.transform.localRotation = Quaternion.identity;
                            Debug.Log("Equipped item is " + CurrentselectedItem.name);

                            currentlyEquipedItem = equippedItem;

                        }
                    }
                }

            }
            else
            {
                Debug.Log("Slot 2 selected already Performed");
            }
        }
    }

     public void setToSlot5(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(4);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                {
                    {
                        selectedItemName = CurrentselectedItem.name;
                        Debug.Log("Selected item is " + CurrentselectedItem.name);

                        if (CurrentselectedItem.prefab != null)
                        {
                            selectedItem = CurrentselectedItem.prefab;
                            selectedItemName = CurrentselectedItem.name;

                            Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                            GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                            equippedItem.transform.SetParent(playerHand);
                            equippedItem.transform.localPosition = Vector3.zero;
                            equippedItem.transform.localRotation = Quaternion.identity;
                            Debug.Log("Equipped item is " + CurrentselectedItem.name);

                            currentlyEquipedItem = equippedItem;
                            {
                            }
                        }
                    }
                }

            }
            else
            {
                Debug.Log("Slot 2 selected already Performed");
            }
        }

     }
     public void setToSlot6(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(5);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                {
                    {
                        selectedItemName = CurrentselectedItem.name;
                        Debug.Log("Selected item is " + CurrentselectedItem.name);

                        if (CurrentselectedItem.prefab != null)
                        {
                            selectedItem = CurrentselectedItem.prefab;
                            selectedItemName = CurrentselectedItem.name;

                            Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                            GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                            equippedItem.transform.SetParent(playerHand);
                            equippedItem.transform.localPosition = Vector3.zero;
                            equippedItem.transform.localRotation = Quaternion.identity;
                            Debug.Log("Equipped item is " + CurrentselectedItem.name);

                            currentlyEquipedItem = equippedItem;

                        }
                    }
                }
            }
            else
            {
                Debug.Log("Slot 2 selected already Performed");
            }
        }

    }
    public void setToSlot7(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (inventorySlots[selctedSlot].isClicked == false)
            {
                inventorySlots[selctedSlot].isClicked = true;

                ChangeSelectedSlot(6);
                ItemScript CurrentselectedItem = GetSelectedItem(false);            //gets the item in the current slot 
                if (CurrentselectedItem == null)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);

                    }
                    selectedItemName = "";
                    selectedItem = null;
                    return;
                }
                if (playerHand.childCount == 0 || selectedItemName != CurrentselectedItem.name)
                {
                    if (playerHand.childCount > 0)
                    {
                        Destroy(playerHand.GetChild(0).gameObject);
                    }
                }
                if (CurrentselectedItem != null && selectedItemName != CurrentselectedItem.name)    // checks if there is an item in the slot and if it is different from the currently equipped item
                {
                    selectedItemName = CurrentselectedItem.name;
                    Debug.Log("Selected item is " + CurrentselectedItem.name);
                    if (CurrentselectedItem.prefab != null)
                    {
                        {
                            selectedItemName = CurrentselectedItem.name;
                            Debug.Log("Selected item is " + CurrentselectedItem.name);

                            if (CurrentselectedItem.prefab != null)
                            {
                                selectedItem = CurrentselectedItem.prefab;
                                selectedItemName = CurrentselectedItem.name;

                                Bow.GetComponent<BowScript>().CurrentSelect = CurrentselectedItem;

                                GameObject equippedItem = Instantiate(selectedItem, playerHand.position, Quaternion.identity);
                                equippedItem.transform.SetParent(playerHand);
                                equippedItem.transform.localPosition = Vector3.zero;
                                equippedItem.transform.localRotation = Quaternion.identity;
                                Debug.Log("Equipped item is " + CurrentselectedItem.name);

                                currentlyEquipedItem = equippedItem;
                            }

                            else
                            {

                            }
                        }

                    }
                    else
                    {
                        Debug.Log("Slot 2 selected already Performed");
                    }
                }

            }
        }
    }
    void ChangeSelectedSlot(int newValue) 
            {
                if (selctedSlot >= 0)
                {
                    inventorySlots[selctedSlot].Deslect();
                }

                inventorySlots[newValue].Select();
                selctedSlot = newValue;

            }

    public bool AddItem(ItemScript item)
        
    {
        // check if item is stackable and already in inventory
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            inventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null && itemInSlot.item == item && itemInSlot.count < maxStackedItems && item.stackable == true)
            {
                itemInSlot.count++;
                itemInSlot.RefreshCount();
                return true;
            }
        }
        // finds an enpty slot
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            inventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }
        return false;
    }

    void SpawnNewItem(ItemScript item, inventorySlot slot)
    {
        GameObject newItemGo = Instantiate(InventoryitemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }

    public ItemScript GetSelectedItem(bool use)
    {


        if (selctedSlot < 0 || selctedSlot >= inventorySlots.Length)
        {
            Debug.LogWarning("Selected slot index out of range: " + selctedSlot);
            return null; // Safe exit, avoids IndexOutOfRangeException
        }

        inventorySlot slot = inventorySlots[selctedSlot];

        // Check if slot has an item
        InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
        if (itemInSlot != null)
        {
            return itemInSlot.item;
        }

        return null; 

        //inventorySlot slot = inventorySlots[selctedSlot];
        //InventoryItem itemInSLot = slot.GetComponentInChildren<InventoryItem>();

        //if (itemInSLot != null )
        //{
        //    ItemScript item = itemInSLot.item; 
        //    return item;
        //}
        //else
        //{
        //    return null;
        //} 

    }

}
