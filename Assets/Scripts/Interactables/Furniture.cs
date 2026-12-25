using UnityEngine;
using TMPro;

public class Furniture : MonoBehaviour
{
    public TMP_Text descriptionText;
    public string description = "Кровать";

    void Start()
    {
        descriptionText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            descriptionText.text = description;
            descriptionText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            descriptionText.gameObject.SetActive(false);
        }
    }
}
