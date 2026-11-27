using TMPro;
using UnityEngine;

/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>

public class SummaryUIElement : MonoBehaviour {

    [SerializeField] private TMP_Text identifierText;
    [SerializeField] private TMP_Text scoreText;

    public void Initialize(string identifier, string score) {
        this.identifierText.text = identifier;
        this.scoreText.text = score;
    }
}
