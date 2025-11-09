using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{

    public GameObject blue;
    public GameObject purple;
    private Color32 purpleColorTrans = new Color32(173, 119, 255, 128);
    private Color32 purpleColorOpaque = new Color32(173, 119, 255, 255);
    private Color32 blueColorTrans = new Color32(158, 255, 237, 128);
    private Color32 blueColorOpaque = new Color32(158, 255, 237, 255);

    private bool color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //setPurple();
        color = false;
        if (purple != null)
        {
            purple.GetComponent<Rigidbody2D>().simulated = true;
            purple.GetComponent<Tilemap>().color = purpleColorOpaque;
        }
        if (blue != null)
        {
            blue.GetComponent<Rigidbody2D>().simulated = false;
            blue.GetComponent<Tilemap>().color = blueColorTrans;
        }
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
                purple.GetComponent<Tilemap>().color = purpleColorOpaque; //purple semi-transparent
                blue.GetComponent<Rigidbody2D>().simulated = false; //blue colliders on
                blue.GetComponent<Tilemap>().color = blueColorTrans; //blue opaque
                color = false; //change state
            }
            else
            {
                purple.GetComponent<Rigidbody2D>().simulated = false;
                purple.GetComponent<Tilemap>().color = purpleColorTrans;
                blue.GetComponent<Rigidbody2D>().simulated = true;
                blue.GetComponent<Tilemap>().color = blueColorOpaque;
                color = true;
            }
        }
    }
}
