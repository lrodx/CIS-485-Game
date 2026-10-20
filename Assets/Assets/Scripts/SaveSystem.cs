
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.IO;

[System.Serializable]
public class SaveData
{
    public float playerX;
    public float playerY;
    public float playerZ;
    public string sceneName;
}

public class SaveSystem : MonoBehaviour
{
    private string savePath;

    void Awake()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "savefile.json"
        );
    }

    public void SaveGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("Player not found!");
            return;
        }

        SaveData data = new SaveData();

        data.playerX = player.transform.position.x;
        data.playerY = player.transform.position.y;
        data.playerZ = player.transform.position.z;
        data.sceneName = SceneManager.GetActiveScene().name;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Game Saved! " + savePath);
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("No save file found!");
            return;
        }

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data.sceneName != SceneManager.GetActiveScene().name)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(data.sceneName);
        }
        else
        {
            RestorePlayer(data);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        RestorePlayer(data);
    }

    private void RestorePlayer(SaveData data)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Vector3 savedPosition = new Vector3(
                data.playerX,
                data.playerY,
                data.playerZ
            );

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.position = new Vector2(
                    data.playerX,
                    data.playerY
                );

                rb.linearVelocity = Vector2.zero;
            }

            player.transform.position = savedPosition;

            Debug.Log("Game Loaded!");
        }
        else
        {
            Debug.LogWarning("Player not found when loading!");
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            SaveGame();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadGame();
        }
    }
}
