using UnityEngine;

public class MarketStall : MonoBehaviour, IInteractable {
    public MarketUI marketUI;

    public void Interact(GameObject player) {
        if (marketUI != null) {
            marketUI.TogglePanel();
        }
    }
}
