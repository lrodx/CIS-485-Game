
using UnityEngine;
using UnityEngine.InputSystem;

public class DynamicWeather : MonoBehaviour
{
    private int weather = 0;
    private float timer = 0f;
    private float lightningTimer = 0f;

    private string[] weatherNames =
    {
        "SUNNY", "RAINY", "STORMY"
    };

    private Color[] weatherColors =
    {
        new Color(0f, 0f, 0f, 0f),
        new Color(0.10f, 0.20f, 0.35f, 0.20f),
        new Color(0.05f, 0.08f, 0.15f, 0.45f)
    };

    private Vector2[] raindrops = new Vector2[100];

    void Start()
    {
        for (int i = 0; i < raindrops.Length; i++)
        {
            raindrops[i] = new Vector2(
                Random.Range(0f, 1f),
                Random.Range(0f, 1f)
            );
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Change weather automatically every 20 seconds
        if (timer >= 20f)
        {
            timer = 0f;
            ChangeWeather();
        }

        // Press N to change weather manually
        if (Keyboard.current != null &&
            Keyboard.current.nKey.wasPressedThisFrame)
        {
            timer = 0f;
            ChangeWeather();
        }

        if (weather == 2)
            lightningTimer += Time.deltaTime;

        // Animate rain
        if (weather > 0)
        {
            for (int i = 0; i < raindrops.Length; i++)
            {
                raindrops[i].y += Time.deltaTime *
                    (weather == 2 ? 1.2f : 0.7f);

                raindrops[i].x -= Time.deltaTime * 0.15f;

                if (raindrops[i].y > 1f)
                {
                    raindrops[i] = new Vector2(
                        Random.Range(0f, 1f), 0f
                    );
                }

                if (raindrops[i].x < 0f)
                    raindrops[i].x = 1f;
            }
        }
    }

    void ChangeWeather()
    {
        weather = (weather + 1) % 3;

        Debug.Log("Weather changed to: " + weatherNames[weather]);
    }

    void OnGUI()
    {
        // Draw weather tint
        if (weather > 0)
        {
            Color old = GUI.color;
            GUI.color = weatherColors[weather];

            GUI.DrawTexture(
                new Rect(0, 0, Screen.width, Screen.height),
                Texture2D.whiteTexture
            );

            GUI.color = old;
        }

        // Draw falling rain
        if (weather > 0)
        {
            Color old = GUI.color;
            GUI.color = new Color(0.65f, 0.85f, 1f, 0.65f);

            int count = weather == 2 ? 100 : 50;

            for (int i = 0; i < count; i++)
            {
                GUI.DrawTexture(
                    new Rect(
                        raindrops[i].x * Screen.width,
                        raindrops[i].y * Screen.height,
                        2,
                        weather == 2 ? 22 : 13
                    ),
                    Texture2D.whiteTexture
                );
            }

            GUI.color = old;
        }

        // Lightning flash during storms
        if (weather == 2 && lightningTimer > 5f)
        {
            Color old = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.55f);

            GUI.DrawTexture(
                new Rect(0, 0, Screen.width, Screen.height),
                Texture2D.whiteTexture
            );

            GUI.color = old;

            if (lightningTimer > 5.12f)
                lightningTimer = 0f;
        }

        
    }
}
