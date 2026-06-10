using UnityEngine;
using System.Collections.Generic;

public class AbortTrigger : MonoBehaviour
{
    [SerializeField] private SceneTransitionManager manager;
    [SerializeField] private List<Collider2D> collidersToReenable = new List<Collider2D>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && manager != null)
        {
            // Re-enable colliders passed in
            foreach (var col in collidersToReenable)
            {
                if (col != null) col.enabled = true;
            }


            manager.AbortRoutine();
        }
    }
}
