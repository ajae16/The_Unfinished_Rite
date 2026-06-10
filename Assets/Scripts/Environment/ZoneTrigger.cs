using UnityEngine;

public class BackgroundZoneTrigger : MonoBehaviour {
    [SerializeField] private BackgroundTransitionManager manager;
    [SerializeField] private GameObject backgroundToActivate;

    [Header("Zone Music")]
    [SerializeField] private AudioClip zoneMusic;
    [SerializeField] private float musicVolume = 1f;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")) {
            manager.SwitchBackground(backgroundToActivate);
            if (zoneMusic != null && AudioManager.Instance != null) {
                AudioManager.Instance.PlayMusic(zoneMusic, musicVolume, fade: true, fadeTime: 0.5f);
            }
        }
    }
}
