using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Night_Change : MonoBehaviour
{
    public GameObject filter;
    private Light2D light2D;
    private Key interactKey = Key.F;
    private bool inBed = false;
    private bool isNight = false;

    private void Awake()
    {
        light2D = filter.GetComponent<Light2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        inBed = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        inBed = false;
    }

    private void Update()
    {
        if (Keyboard.current[interactKey].wasPressedThisFrame && (inBed == true) && (isNight == false))
        {
            light2D.enabled = true;
            isNight = true;
        }
        else if (Keyboard.current[interactKey].wasPressedThisFrame && (inBed == true) && (isNight == true))
        {
            light2D.enabled = false;
            isNight = false;
        }
    }
}
