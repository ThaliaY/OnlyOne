using UnityEngine;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{

    public GameObject blue;
    public GameObject purple;

    private bool color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //setPurple();
        color = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnToggleValueChanged(bool isOn)
    {
        if (purple != null)
        {
            
            if (color)
            {
                purple.GetComponent<Rigidbody2D>().simulated = true; //purple colliders off
                blue.GetComponent<Rigidbody2D>().simulated = false; //blue colliders on
                color = false; //change state
            }
            else
            {
                purple.GetComponent<Rigidbody2D>().simulated = false;
                blue.GetComponent<Rigidbody2D>().simulated = true;
                color = true;
            }
        }
    }
}
