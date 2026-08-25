using UnityEngine;

public class DragonEgg : MonoBehaviour
{
    public static float bottomY = -30f;

    private void OnTriggerEnter(Collider other)
    {
        Renderer rend = GetComponent<Renderer>();

        if (rend != null)
        {
            rend.enabled = false;
        }
    }

    private void Update()
    {
        if (transform.position.y < bottomY)
        {
            Destroy(gameObject);
            DragonPicker apScript = Camera.main.GetComponent<DragonPicker>();
            apScript.DragonEggdestroyed();
        }
    }
}