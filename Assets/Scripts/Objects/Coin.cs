using UnityEngine;

public class CoinPickup : MonoBehaviour {
    public enum CoinType { Copper, Silver, Gold }
    public CoinType coinType;
    public int amount = 1;

    [Header("Float Animation")]
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 2f;
    private Vector3 startPos;

    void Start() {
        startPos = transform.position;
    }

    void Update() {
        float y = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPos + new Vector3(0, y, 0);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        PlayerRuntimeStats stats = other.GetComponent<PlayerRuntimeStats>();
        if (stats != null) {
            switch (coinType) {
                case CoinType.Copper:
                    stats.AddCopper(amount);
                    break;
                case CoinType.Silver:
                    stats.AddSilver(amount);
                    break;
                case CoinType.Gold:
                    stats.AddGold(amount);
                    break;
            }

            Debug.Log($"Player picked up {amount} {coinType} coin(s). " +
                      $"Total: {stats.copperCoins}c {stats.silverCoins}s {stats.goldCoins}g");

            Destroy(gameObject);
        }
    }
}
