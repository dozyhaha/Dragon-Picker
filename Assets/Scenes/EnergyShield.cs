using UnityEngine;
using UnityEngine.UI;
public class EnergyShield : MonoBehaviour
{
    public Text scoredGT;

    void Start()
    {
        GameObject scoredGO = GameObject.Find("Score");
        scoredGT = scoredGO.GetComponent<Text>();
        scoredGT.text = "0";
    }
    void Update()
    {
        Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);
        Vector3 pos = this.transform.position;
        pos.x = mousePos3D.x;
        this.transform.position = pos;

    }
    private void OnCollisionEnter(Collision coll)
    {
        GameObject Collided = coll.gameObject;

        if (Collided.tag == "DragonEgg")

        {
            Destroy(Collided);
        }
        int score = int.Parse(scoredGT.text);
        score+=1;
        scoredGT.text = score.ToString();

    }
}
