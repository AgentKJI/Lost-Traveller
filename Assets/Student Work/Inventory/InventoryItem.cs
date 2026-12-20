using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{


    [Header("UI")]
    public Image Image;
    public Text CountText;

    [HideInInspector] public Transform parentAfterDrag;
    [HideInInspector] public ItemScript item;
    [HideInInspector] public int count = 1;


    public void InitialiseItem(ItemScript newItem) // called when the item is first created in the inventory, sets up the image and count
    {
        item = newItem;
        Image.sprite = newItem.image;
        RefreshCount();

    }

    public void RefreshCount()
    {

        CountText.text = count.ToString();
        bool textActive = count > 1;    
        CountText.gameObject.SetActive(textActive);

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("BeginDragging");
        Image.raycastTarget = false;
        parentAfterDrag = transform.parent; 
        transform.SetParent(transform.root);
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        //transform.position = Input.mousePosition;
        //Debug.Log(Input.mousePosition);
        transform.position = eventData.position;

    }



    public void OnEndDrag(PointerEventData eventData)
    {
        Image.raycastTarget = true;
        transform.SetParent(parentAfterDrag);
        Debug.Log("EndDrag");
    }
}   

