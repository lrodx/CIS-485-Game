using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Change : MonoBehaviour
{
    
    public string sceneToLoad;
    public GameObject player;
    public float posX;
    public float posY;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Scene_Change_Data.new_position = new Vector2(posX, posY);
            Scene_Change_Data.has_position = true;
            SceneManager.LoadScene(sceneToLoad);
        }
    }

}
