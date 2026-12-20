using System.ComponentModel;
using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;


[CreateAssetMenu(menuName ="Scriptable object/Item")]
public class ItemScript : ScriptableObject
{
   

   
    [Header("Only Gameplay")]
    public TileBase tile;
    public ItemType type;
    public ActionType actionType;
    public Vector2Int range = new Vector2Int(5, 4);


    [Header("Only UI")]
    public bool stackable = true;



    [Header("Both")]
    public Sprite image;
    public GameObject prefab;
}

public enum ItemType
{
    None,
    Consumable,
    Tool,
    Material
}   

public enum ActionType
{
    Dig,
    Mine
}
