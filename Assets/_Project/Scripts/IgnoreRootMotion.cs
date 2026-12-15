using UnityEngine;

// Put this on the same object as the Animator (the girl).
// Unity hands root motion to OnAnimatorMove instead of moving the model.
// Leaving it empty throws the root motion away, so the Rigidbody alone moves the player.
public class IgnoreRootMotion : MonoBehaviour
{
    void OnAnimatorMove() { }
}
