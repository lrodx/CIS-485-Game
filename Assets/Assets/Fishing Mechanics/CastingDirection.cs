using UnityEngine;

public class CastingDirection : MonoBehaviour
{
    public Animator Player_Animator;
    public Transform bobber;
    public Transform rod;
    public float castDistance = 2f; //variable is needed as the charge up value changes over time
    void Update()
    {
        float direction = Player_Animator.GetFloat("Last_Dir"); //1 = Down, 2 = Up, 3 = Left, and 4 = Right

        if(direction == 1) //down
        {
            rod.localPosition = new Vector3(0,-1f, 0);
            bobber.localPosition = new Vector3(0, -castDistance, 0);
        }

        else if(direction == 2) //up
        {
            rod.localPosition = new Vector3(0,1f, 0);
            bobber.localPosition = new Vector3(0, castDistance, 0);
        }

        else if(direction == 3) //left
        {
            rod.localPosition = new Vector3(-1f, 0, 0);
            bobber.localPosition = new Vector3(-castDistance, 0, 0);
        }

        else //right
        {
            rod.localPosition = new Vector3(1f, 0, 0);
            bobber.localPosition = new Vector3(castDistance, 0, 0);
        }
    }
}
