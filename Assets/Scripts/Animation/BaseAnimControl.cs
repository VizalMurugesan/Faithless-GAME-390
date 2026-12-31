using UnityEngine;

public abstract class BaseAnimControl : MonoBehaviour
{
    Vector2 movement;
    public Animator anim;

    public void UpdateMovement(Vector2 move)
    {
        movement = move;
    }

    public void UpdateMoveDir()
    {
        if(movement.x  > 0)
        {
            anim.SetInteger("Direction", 0);
        }
        else if(movement.x  < 0)
        {
            anim.SetInteger("Direction", 1);
        }
        else if( movement.y < 0)
        {
            anim.SetInteger("Direction", 2);
        }
        else if(movement.y > 0)
        {
            anim.SetInteger("Direction", 3);
        }
    }
}
