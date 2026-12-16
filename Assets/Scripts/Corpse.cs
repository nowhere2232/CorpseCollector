using UnityEngine;

public class Corpse : MonoBehaviour
{
    public void Clean()
    {
        GameManager.instance.AddCleaned();
        Destroy(gameObject);
    }
}
