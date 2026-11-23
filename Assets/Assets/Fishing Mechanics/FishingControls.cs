using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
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
    bool onWater; //this is true when the player casts the bobber into the water
    public CastingDirection castingDirection; //references CastingDirection script allowing us to change the distance
    public float maxCastDistance = 10f; //how far the bobber is allowed to go
    public SpriteRenderer bobberSprite; //created to help make the bobber look transparent when charging

    public GameObject minigame;
    public FishingMinigame minigameScript; //to read whether the minigame was won or lost
    bool waitForRelease; //true right after the minigame, until right-click is let go
    Dictionary<string, Sprite> spriteLookup;
    int currentFishId = -1;

    public float fishDisplayTime = 3f; // seconds the caught fish stays on screen
    Coroutine hideFishRoutine;

    IEnumerator HideFishAfterDelay()
    {
        yield return new WaitForSeconds(fishDisplayTime);
        hookedFish.SetActive(false);
        hideFishRoutine = null;
    }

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
        if (Mouse.current.rightButton.wasPressedThisFrame) Debug.Log("slot holds: " + minigame.name + " | open: " + minigame.activeSelf + " | script is on: " + gameObject.name, minigame);

    if (minigame.activeSelf)
    {
        if (minigameScript.won || minigameScript.lost)
        {
            minigame.SetActive(false);
            rod.SetActive(false);
            bobber.SetActive(false);
            hookedFish.SetActive(minigameScript.won); //fish only shows if they won
            if (minigameScript.won)
            {
                if (hideFishRoutine != null) StopCoroutine(hideFishRoutine);
                hideFishRoutine = StartCoroutine(HideFishAfterDelay());
            }
            audioSource.PlayOneShot(reelSound, 0.4f);
            waitForRelease = true;
            if (minigameScript.won == true)
            {
                Player_Inventory.Items.Add(currentFishId);
                QuestManager.Instance?.CatchFish();
                }
        }
        return;
    }
        if (waitForRelease) //ignore the mouse until right-click is let go, so the minigame doesn't start a new cast
        {
            if (!Mouse.current.rightButton.isPressed) waitForRelease = false;
            return;
        }
        
        if (!rod.activeSelf) //can only charge when the rod is put away
        {
            if(Mouse.current.rightButton.wasPressedThisFrame)
            {
                castingDirection.castDistance = 1f; //starts with one unit to charge
            }
            if (Mouse.current.rightButton.isPressed && castingDirection.castDistance < maxCastDistance) //when right click is still held and the cast hasnt reached max distance
            {
                castingDirection.castDistance += 3f * Time.deltaTime; //increases castingDirection length by 3 every second
            }
            bobber.SetActive(Mouse.current.rightButton.isPressed); //show the bobber while charging
            bobberSprite.color = new Color(1, 1, 1, 0.5f); //gives the bobber transparent effect
        }
        
        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            if(rod.activeSelf && timer <= 0 && onWater)
            {
                alertIndication.SetActive(false);
                minigame.SetActive(true);
                return;
            }
            bool fishing = !rod.activeSelf;
            if (fishing)
            {
                timer = Random.Range(2f, 8f); //timer for fish to appear will be between 2-8 seconds
                //onWater = water.OverlapPoint(bobber.transform.position); //checks if the bobber is in water
                onWater = water != null && water.OverlapPoint(bobber.transform.position); //no water in this scene = can't fish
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
            if (!int.TryParse(spriteName.Substring(spriteName.LastIndexOf('_') + 1), out currentFishId))
            {
                currentFishId = -1;
            }
            bobberSprite.color = Color.white; //removes transparency for the bobber
            rod.SetActive(fishing); //appear when casting, disappear when reeling in
            bobber.SetActive(fishing); //appear when casting, disappear when reeling in
            alertIndication.SetActive(false); //clears the indicator
        }

        if(rod.activeSelf && timer > 0 && onWater) //timer until the fish bites AND if the bobber is in water (FISH SPAWN TIMER)
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                alertIndication.SetActive(true);
                reactionTimer = reactionTime;
            }
        }

         if(rod.activeSelf && timer <= 0 && reactionTimer > 0) //timer the player has to reel in the fish (REEL IN TIMER)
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
