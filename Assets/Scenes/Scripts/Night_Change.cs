using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Night_Change : MonoBehaviour
{
    public GameObject filter;
    private Light2D light2D;
    private Key interactKey = Key.E;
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
            StartCoroutine(SetNight());
        }
        else if (Keyboard.current[interactKey].wasPressedThisFrame && (inBed == true) && (isNight == true))
        {
            StartCoroutine(SetDay());
        }
    }

    private IEnumerator SetNight()
    {
        Scene_Fader.Instance.FadeOut();
        yield return new WaitForSeconds(0.5f);
        light2D.enabled = true;
        isNight = true;
        Scene_Fader.Instance.FadeIn();
    }

    private IEnumerator SetDay()
    {
        Scene_Fader.Instance.FadeOut();
        yield return new WaitForSeconds(0.5f);
        light2D.enabled = false;
        isNight = false;
        Scene_Fader.Instance.FadeIn();
    }
}
