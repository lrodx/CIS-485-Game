using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Player_Scene_Placement : MonoBehaviour
{
    void Start()
    {

        if (Scene_Change_Data.has_position == true) {

            transform.position = Scene_Change_Data.new_position;
            Scene_Change_Data.has_position = false;
            
        }

        GameObject nightLight = GameObject.FindWithTag("night_light");
        if (nightLight != null)
            nightLight.GetComponent<Light2D>().enabled = Scene_Change_Data.is_night;
        
    }

}
