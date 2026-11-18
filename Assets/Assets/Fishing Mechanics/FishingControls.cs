using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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
    public SpriteRenderer hookedFishSprite; //shows the hooked fish
    public Collider2D water; //collider for water tiles
    bool onWater;
    public CastingDirection castingDirection; //how far the bobber is allowed to go
    public float maxCastDistance = 10f;
    public SpriteRenderer bobberSprite; //created to help make the bobber look transparent when charging
    Dictionary<string, Sprite> spriteLookup;

    void Start()
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>("fishing icons 16x16");
        spriteLookup = new Dictionary<string, Sprite>();
        foreach (Sprite s in sprites)
        {
            spriteLookup[s.name] = s;
        }
    }

    void Update()
    {
        if (!rod.activeSelf)
        {
            if(Mouse.current.rightButton.wasPressedThisFrame)
            {
                castingDirection.castDistance = 1f;
            }
            if (Mouse.current.rightButton.isPressed && castingDirection.castDistance < maxCastDistance)
            {
                castingDirection.castDistance += 3f * Time.deltaTime; //increases by 2 every second
            }
            bobber.SetActive(Mouse.current.rightButton.isPressed); //show the bobber while charging
            bobberSprite.color = new Color(1, 1, 1, 0.5f); //gives the bobber transparent effect
        }
        
        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            bool fishing = !rod.activeSelf;
            if (fishing)
            {
                timer = Random.Range(2f, 8f); //timer for fish to appear will be between 2-8 seconds
                onWater = water.OverlapPoint(bobber.transform.position); //checks if the bobber is in water
                if (!onWater) //if the bobber isnt in water reel back in
                {
                    fishing = false;
                    audioSource.PlayOneShot(reelSound, 0.5f);
                }
                else
                {
                    audioSource.PlayOneShot(castSound);
                }
            }
            else
            {
                audioSource.PlayOneShot(reelSound, 0.5f);
            }
            // int randomPondFish = Random.Range(0, pondFish.Length); 
            // hookedFishSprite.sprite = pondFish[randomPondFish]; //show the fish sprite based on the list of pondFishes and random #
            string sceneName = SceneManager.GetActiveScene().name;
            string spriteName = Fishing_Pools.GetRandomFish(sceneName);
            if (spriteLookup.TryGetValue(spriteName, out Sprite fishSprite))
            {
                hookedFishSprite.sprite = fishSprite;
            } else
            {
                Debug.LogWarning($"No sprite found for name: {spriteName}");
                Debug.LogWarning($"Current scene: {sceneName}, Sprite name: {spriteName}");
            }
            bobberSprite.color = Color.white; //removes transparency for the bobber
            rod.SetActive(fishing); //appear when casting, disappear when reeling in
            bobber.SetActive(fishing); //appear when casting, disappear when reeling in
            hookedFish.SetActive(!fishing && timer <= 0); //only occurs when reeling in
            alertIndication.SetActive(false); //clears the indicator
        }

        if(rod.activeSelf && timer > 0 && onWater) //timer until the fish bites AND if the bobber is in water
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
