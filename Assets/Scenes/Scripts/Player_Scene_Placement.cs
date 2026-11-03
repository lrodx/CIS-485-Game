using UnityEngine;

public class Player_Scene_Placement : MonoBehaviour
{

    void Start()
    {

        if (Scene_Change_Data.has_position == true) {

            transform.position = Scene_Change_Data.new_position;
            Scene_Change_Data.has_position = false;
            
        }
        
    }

}
