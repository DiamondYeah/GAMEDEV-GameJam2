using UnityEngine;

[CreateAssetMenu(fileName = "ItemStats", menuName = "Scriptable Objects/ItemStats")]
public class ItemStats : ScriptableObject
{
    [Header("Item Information")]
    public string itemName;

    [Space(14)]
    [Header("Assets & Item Prefabs")]
    public Sprite itemImage;
    public GameObject itemPrefab;
}
