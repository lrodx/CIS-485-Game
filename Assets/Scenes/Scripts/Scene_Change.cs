
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Change : MonoBehaviour
{
    public string sceneToLoad;
    public GameObject player;
    public float posX;
    public float posY;

    private bool isTransitioning = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger entered by: " + collision.name);

        if (isTransitioning)
            return;

        if (!collision.CompareTag("Player"))
            return;

        isTransitioning = true;

        Debug.Log(
            "TRANSITION STARTED: " +
            SceneManager.GetActiveScene().name +
            " -> " + sceneToLoad
        );

        Scene_Change_Data.new_position = new Vector2(posX, posY);
        Scene_Change_Data.has_position = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneToLoad);
    }
}
