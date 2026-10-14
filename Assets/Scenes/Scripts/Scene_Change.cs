using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_Change : MonoBehaviour
{
    
    public string sceneToLoad;
    public GameObject player;
    public float pos1;
    public float pos2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(sceneToLoad);
            player.transform.position = new Vector2(pos1, pos2);
        }
    }

}
