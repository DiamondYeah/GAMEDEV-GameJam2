using UnityEngine;

[CreateAssetMenu(fileName = "ItemStats", menuName = "Scriptable Objects/ItemStats")]
public class ItemStats : ScriptableObject
{
    [Header("Item Information")]
    [Tooltip("Name of item")]
    public string itemName;
    [Tooltip("Audio and corresponding stats of audio clip")]
    public AudioStats audioClip;

    [Space(14)]
    [Header("Assets & Item Prefabs")]
    public Sprite itemImage;
    public GameObject itemPrefab;
}
