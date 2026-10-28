using UnityEngine;
using UnityEngine.InputSystem;

public class FishingControls : MonoBehaviour
{
    public GameObject rod;
    public GameObject bobber;
    public AudioSource audioSource;
    public AudioClip castSound;
    public GameObject alertIndication;
    public bool IsFishing => rod.activeSelf;
    public float minWaitTime = 2f;
    public float maxWaitTime = 8f;
    public float reactionTime =1.5f;
    public float timer;
    public float reactionTimer;
    public GameObject hookedFish;

    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            bool fishing = !rod.activeSelf;
            if (fishing) 
            {
                audioSource.PlayOneShot(castSound);
                timer = Random.Range(2f, 8f);
            }
            rod.SetActive(fishing);
            bobber.SetActive(fishing);
            hookedFish.SetActive(!fishing && timer <= 0);
            alertIndication.SetActive(false);
        }

        if(rod.activeSelf && timer > 0)
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                alertIndication.SetActive(true);
                reactionTimer = reactionTime;
            }
        }

         if(rod.activeSelf && timer <= 0 && reactionTimer > 0)
        {
            reactionTimer -= Time.deltaTime;
            if(reactionTimer <= 0)
            {
                rod.SetActive(false);
                bobber.SetActive(false);
                alertIndication.SetActive(false);
            }
        }
    }
}
