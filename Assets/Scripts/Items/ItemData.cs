using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Items/Item Data")]
public class ItemData : ScriptableObject {
    public string itemID;
    public string displayName;
    public Sprite icon;
}
