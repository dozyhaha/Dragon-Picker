using UnityEngine;
using UnityEngine.InputSystem;

public class simple : MonoBehaviour
{
    public GameObject obj;
    public GameObject obj2;
    
    public GameObject obj3;
    public GameObject obj4;
    public GameObject obj5;



    void Start()
    {
        print("Goodbye World!");
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            Destroy(obj);
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            Destroy(obj2);   
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            Destroy(obj3);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            Destroy(obj4);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            Destroy(obj5);
        }
        print("Goodbye World!");
    }
}
