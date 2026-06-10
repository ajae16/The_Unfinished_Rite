using UnityEngine;

public class CharacterSelector : MonoBehaviour {
    public GameObject adventurerMale;
    public GameObject adventurerFemale;
    public GameObject characterUI;

    void Start() {
        string selectedCharacter = PlayerPrefs.GetString("SelectedCharacter", "AdventurerMale");

        if (selectedCharacter == "AdventurerMale") {
            adventurerMale.SetActive(true);
            adventurerFemale.SetActive(false);
            characterUI.SetActive(true);
        } else if (selectedCharacter == "AdventurerFemale") {
            adventurerFemale.SetActive(true);
            adventurerMale.SetActive(false);
            characterUI.SetActive(true);
        } else {
            Debug.LogWarning("No Character selected");
        }
        Debug.Log("Activated character: " + selectedCharacter);
    }
}
