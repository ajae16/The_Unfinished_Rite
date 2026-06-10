using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUI : MonoBehaviour {
    public SlimeAI enemy;          
    public Image healthFill;       // Foreground image of health bar

    void LateUpdate() {
        if (enemy != null && healthFill != null) {
            float ratio = enemy.currentHealth / enemy.maxHealth;
            healthFill.fillAmount = ratio;

            // Counter the enemy sprite flip
            transform.localScale = new Vector3(Mathf.Sign(transform.parent.localScale.x), 1, 1);
        }
    }
}
