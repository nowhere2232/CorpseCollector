using UnityEngine;
using TMPro;

public class Cat : MonoBehaviour
{
    public TMP_Text meowText;

    public void Pet()
    {
        meowText.gameObject.SetActive(true);
        Invoke(nameof(HideMeow), 2f);
    }

    void HideMeow()
    {
        meowText.gameObject.SetActive(false);
    }
}
