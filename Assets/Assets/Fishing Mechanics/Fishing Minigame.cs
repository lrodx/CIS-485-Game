using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class FishingMinigame : MonoBehaviour
{
    public Slider marker;
    public float moveSpeed = 0.75f;
    public float holdTime = 2f;
    public float timeLimit = 6f;
    public float held;
    public float timeLeft;
    public bool won;
    public bool lost;
    public Slider progressBar; //fills up as you stay in the green zone

    void OnEnable()
    {
        marker.value = 0f;
        held = holdTime * 0.3f; //starts the progress bar at 30% for cushion room
        timeLeft = timeLimit;
        won = false;
        lost = false;
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            marker.value += moveSpeed * Time.deltaTime; //holding right-click raises the handle
        }
        else
        {
            marker.value -= moveSpeed * Time.deltaTime; //letting go lets it fall
        }

        if (marker.value > 0.4f && marker.value < 0.6f)
        {
            held += Time.deltaTime; //count time spent in the green zone
        }

        else if (held > 0)
        {
            held -= Time.deltaTime;
        }

        timeLeft -= Time.deltaTime;
        progressBar.value = held / holdTime; //0 = empty, 1 = full (caught)
        if (held >= holdTime) won = true;   //bar filled up and fish is caught
        if (held <= 0) lost = true;     //bar became empty and fish got away
    }
}
