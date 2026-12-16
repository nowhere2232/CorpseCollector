using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TMP_Text scoreText;
    public TMP_Text doneText;
    public int totalCorpses = 6;
    private int _cleanedCount = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        doneText.gameObject.SetActive(false);
        UpdateScoreText();
    }

    public void AddCleaned()
    {
        _cleanedCount++;
        UpdateScoreText();
        if (_cleanedCount >= totalCorpses) doneText.gameObject.SetActive(true);
    }

    void UpdateScoreText()
    {
        scoreText.text = "Убрано трупов: " + _cleanedCount + "/" + totalCorpses;
    }
}
