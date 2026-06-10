using UnityEngine;

public class DestructibleObject : MonoBehaviour, IDestructible {
    public LootDrop lootDrop;

    public void DestroyObject() {
        Debug.Log("Object destroyed: " + gameObject.name);

        GameObject player = GameObject.FindWithTag("Player");
        if (lootDrop != null) {
            lootDrop.DropLoot(); 
        }

        Destroy(gameObject);
    }
}