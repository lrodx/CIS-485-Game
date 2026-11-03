using UnityEngine;
using UnityEngine.InputSystem;

public class FishingControls : MonoBehaviour
{
    public GameObject rod;
    public GameObject bobber;
    public AudioSource audioSource;
    public AudioClip castSound;
    public AudioClip reelSound;
    public GameObject alertIndication;
    public bool IsFishing => rod.activeSelf;
    public float minWaitTime = 2f;
    public float maxWaitTime = 8f;
    public float reactionTime =1.5f;
    public float timer; //timer before the indicator appears
    public float reactionTimer; //timer for the reaction time
    public GameObject hookedFish;
    public Sprite[] pondFish;
    public SpriteRenderer hookedFishSprite; //shows the hooked fish

    void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            bool fishing = !rod.activeSelf;
            if (fishing)
            {
                audioSource.PlayOneShot(castSound);
                timer = Random.Range(2f, 8f); //timer for fish to appear will be between 2-8 seconds
            }
            else
            {
                audioSource.PlayOneShot(reelSound);
            }
            int randomPondFish = Random.Range(0, pondFish.Length); 
            hookedFishSprite.sprite = pondFish[randomPondFish]; //show the fish sprite based on the list of pondFishes and random #
            rod.SetActive(fishing); //appear when casting, disappear when reeling in
            bobber.SetActive(fishing); //appear when casting, disappear when reeling in
            hookedFish.SetActive(!fishing && timer <= 0); //only occurs when reeling in
            alertIndication.SetActive(false); //clears the indicator
        }

        if(rod.activeSelf && timer > 0) //timer until the fish bites
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                alertIndication.SetActive(true);
                reactionTimer = reactionTime;
            }
        }

         if(rod.activeSelf && timer <= 0 && reactionTimer > 0) //timer the player has to reel in the fish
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
