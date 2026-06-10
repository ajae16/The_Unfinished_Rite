using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
/*
public class InteractionModuleOld : MonoBehaviour {
    [Header("Interaction Settings")]
    public float interactRange = 1.5f;

    // Allow multiple layer masks
    public LayerMask[] interactableLayerMasks;

    private InventorySystem inventory;
    private HashSet<GlowEffect> glowingObjects = new HashSet<GlowEffect>();

    void Awake() {
        inventory = GetComponent<InventorySystem>();
    }

    
    // Main interaction method
    void Update() {
        // Reset glow on previously highlighted objects
        foreach (var glow in glowingObjects) {
            if (glow != null) glow.SetGlow(false);
        }
        glowingObjects.Clear();

        // Highlight current interactables in range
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
    }

    // --- E key interaction Simple ---
    /*
    public void InteractInRange(GameObject player) {
        Collider2D closest = null;
        float closestDist = float.MaxValue;

        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            foreach (var hit in hits) {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < closestDist) {
                    closest = hit;
                    closestDist = dist;
                }
            }
        }

        if (closest != null) {
            if (closest.TryGetComponent<IInteractable>(out var interactable)) {
                interactable.Interact(player);
            } else if (closest.TryGetComponent<ILootable>(out var lootable)) {
                lootable.TransferLoot(player);
            }
        }
    } */

    /* E key interaction Priority Rules */
/*
    public void InteractInRange(GameObject player) {
        Collider2D chestTarget = null;
        Collider2D itemTarget = null;
        float chestDist = float.MaxValue;
        float itemDist = float.MaxValue;

        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            foreach (var hit in hits) {
                float dist = Vector2.Distance(transform.position, hit.transform.position);

                // --- Chest priority ---
                if (hit.TryGetComponent<ChestLoot>(out var chest)) {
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
*//*
    // --- Mouse pointer interaction (Left Click precision) ---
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

    // --- Helper for PlayerMovement ---
    public bool HasInteractableInRange() {
        foreach (var mask in interactableLayerMasks) {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, mask);
            if (hits.Length > 0) return true;
        }
        return false;
    }
}
*/