using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class FishingMinigame : MonoBehaviour
{
    public Slider marker; //the handle that the player moves up and down
    public float moveSpeed = 0.8f; //the speed that the handle moves
    public float holdTime = 2f; //seconds in the green zone needed to fill the bar
    public float held; //value of how much progress
    public bool won; //true when the progress bar is filled
    public bool lost; //true when the progress bar is empty
    public Slider progressBar; //fills up as you stay in the green zone
    public RectTransform greenZone; //moves the green zone up and down
    public float zoneSpeed = 0.5f; //the speed of the green zone moving
    public float zoneCenter; //the middle of the green zone (0 = bottom, 1 = top)

    void OnEnable() //runs everytime that the minigame opens
    {
        zoneCenter = 0.5f; //green zone starts in the middle
        marker.value = 0.2f; //where the handle gets placed
        held = holdTime * 0.4f; //starts the progress bar at 40% for cushion room
        won = false;
        lost = false;
    }

    void Update()
    {
        zoneCenter = 0.2f + Mathf.PingPong(Time.time * zoneSpeed, 0.6f); //zone slides between 0.2 and 0.8
        greenZone.anchoredPosition = new Vector2(0, (zoneCenter - 0.5f) * 400); //moves the green zone around to match the bar height of 400

        if (Mouse.current.leftButton.isPressed)
        {
            marker.value += moveSpeed * Time.deltaTime; //holding left-click raises the handle
        }
        else
        {
            marker.value -= moveSpeed * Time.deltaTime; //not holding left-click lowers the handle
        }

        if (marker.value > zoneCenter - 0.1f && marker.value < zoneCenter + 0.1f) //checks if the slider is inside the green zone
        {
            held += Time.deltaTime; //count time spent in the green zone
        }
        else if (held > 0)
        {
            held -= Time.deltaTime; //removes progress while the handle is outside of the green zone
        }

        progressBar.value = held / holdTime; //0 = empty, 1 = full (caught)
        if (held >= holdTime) won = true;   //bar filled up and fish is caught
        if (held <= 0) lost = true;         //bar became empty and fish got away
    }
}