using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SmokeSpot : MonoBehaviour
{
    public TMP_Text hintText;
    public TMP_Text messageText;
    public string hint = "Пачка сигарет на столе. Нажмите E, чтобы закурить";
    public string[] messages = {
        "Прекрасная ночь",
        "Что бы сказали родители?",
        "<color=red>Наконец-то.</color>",
        "Вот оно — счастье",
        "Было весело"
    };
    private bool playerNear = false;

    void Start()
    {
        hintText.gameObject.SetActive(false);
        messageText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerNear && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            int index = Random.Range(0, messages.Length);
            messageText.text = messages[index];
            messageText.gameObject.SetActive(true);
            Invoke(nameof(HideMessage), 4f);
        }
    }

    void HideMessage()
    {
        messageText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerNear = true;
            hintText.text = hint;
            hintText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            playerNear = false;
            hintText.gameObject.SetActive(false);
        }
    }
}
