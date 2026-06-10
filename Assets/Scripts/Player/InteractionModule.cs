using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class InteractionModule : MonoBehaviour {
    [Header("Interaction Settings")]
    public float interactRange = 1.5f;
    public LayerMask[] interactableLayerMasks;

    private InventorySystem inventory;
    private HashSet<GlowEffect> glowingObjects = new HashSet<GlowEffect>();

    void Awake() {
        inventory = GetComponent<InventorySystem>();
    }

    void Update() {
        // Reset glow
        foreach (var glow in glowingObjects) {
            if (glow != null) glow.SetGlow(false);
        }
        glowingObjects.Clear();

        // Highlight interactables
        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            foreach (var hit in hits) {
                var glow = hit.GetComponent<GlowEffect>();
                if (glow != null) {
                    glow.SetGlow(true);
                    glowingObjects.Add(glow);
                }
            }
        }

        // Handle E key
        if (Keyboard.current.eKey.wasPressedThisFrame) {
            InteractInRange(gameObject);
        }
    }

    public void InteractInRange(GameObject player) {
        Collider2D saveTarget = null;
        Collider2D chestTarget = null;
        Collider2D itemTarget = null;

        float saveDist = float.MaxValue;
        float chestDist = float.MaxValue;
        float itemDist = float.MaxValue;

        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            foreach (var hit in hits) {
                float dist = Vector2.Distance(transform.position, hit.transform.position);

                // --- SaveObject priority ---
                if (hit.TryGetComponent<SaveTrigger>(out var save)) {
                    if (dist < saveDist) {
                        saveTarget = hit;
                        saveDist = dist;
                    }
                }
                // --- Chest priority ---
                else if (hit.TryGetComponent<ChestLoot>(out var chest)) {
                    if (dist < chestDist) {
                        chestTarget = hit;
                        chestDist = dist;
                    }
                }
                // --- Item fallback ---
                else if (hit.TryGetComponent<PickupItem>(out var pickup)) {
                    if (dist < itemDist) {
                        itemTarget = hit;
                        itemDist = dist;
                    }
                }
                // --- Generic interfaces ---
                else if (hit.TryGetComponent<IInteractable>(out var interactable)) {
                    if (dist < itemDist) {
                        itemTarget = hit;
                        itemDist = dist;
                    }
                }
                else if (hit.TryGetComponent<ILootable>(out var lootable)) {
                    if (dist < itemDist) {
                        itemTarget = hit;
                        itemDist = dist;
                    }
                }
            }
        }

        // --- Execute priority ---
        if (saveTarget != null) {
            saveTarget.GetComponent<SaveTrigger>().Interact(player);
            return;
        }
        if (chestTarget != null) {
            chestTarget.GetComponent<ChestLoot>().OpenChest(player);
            return;
        }
        if (itemTarget != null) {
            if (itemTarget.TryGetComponent<IInteractable>(out var interactable)) {
                interactable.Interact(player);
            } else if (itemTarget.TryGetComponent<ILootable>(out var lootable)) {
                lootable.TransferLoot(player);
            } else if (itemTarget.TryGetComponent<PickupItem>(out var pickup)) {
                pickup.Interact(player);
            }
        }
    }

    public bool InteractAtMouse(GameObject player) {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        foreach (var mask in interactableLayerMasks) {
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero, Mathf.Infinity, mask);
            if (hit.collider != null) {
                float dist = Vector2.Distance(transform.position, hit.collider.transform.position);
                if (dist <= interactRange) {
                    if (hit.collider.TryGetComponent<IInteractable>(out var interactable)) {
                        interactable.Interact(player);
                        return true;
                    }
                    if (hit.collider.TryGetComponent<ILootable>(out var lootable)) {
                        lootable.TransferLoot(player);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public bool HasInteractableInRange() {
        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            if (hits.Length > 0) return true;
        }
        return false;
    }
}
