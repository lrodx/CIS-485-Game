using UnityEngine;

public class CastingDirection : MonoBehaviour
{
    public Animator Player_Animator;
    public Transform bobber;
    public Transform rod;
    void Update()
    {
        float direction = Player_Animator.GetFloat("Last_Dir"); //1 = Down, 2 = Up, 3 = Left, and 4 = Right

        if(direction == 1)
        {
            rod.localPosition = new Vector3(0,-1f, 0);
            bobber.localPosition = new Vector3(0, -5f, 0);
        }

        else if(direction == 2)
        {
            rod.localPosition = new Vector3(0,1f, 0);
            bobber.localPosition = new Vector3(0, 5f, 0);
        }

        else if(direction == 3)
        {
            rod.localPosition = new Vector3(-1f, 0, 0);
            bobber.localPosition = new Vector3(-5f, 0, 0);
        }

        else
        {
            rod.localPosition = new Vector3(1f, 0, 0);
            bobber.localPosition = new Vector3(5f, 0, 0);
        }
    }
}
