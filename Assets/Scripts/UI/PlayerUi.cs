/*using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour {
    [Header("UI References")]
    public Image healthBar;
    public Image gasBar;

    [Header("Player Components")]
    [SerializeField] private PlayerRuntimeStats stats;  
    [SerializeField] private LampGas lampGas;            

    void Update() {
        if (stats != null) {
            healthBar.fillAmount = (float)stats.currentHealth / stats.MaxHealth;
            
            // Flash red if health below 20%
            if ((float)stats.currentHealth / stats.MaxHealth < 0.2f) {
                healthBar.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time, 1));
            } else {
                healthBar.color = Color.white;
            }
        }

        if (lampGas != null) {
            gasBar.fillAmount = lampGas.currentGas / lampGas.MaxGas;
        }
    }
}
*/