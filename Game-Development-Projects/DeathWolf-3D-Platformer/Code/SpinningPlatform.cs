using UnityEngine;

// Rotates a platform around its X axis.
public class SpinningPlatform : MonoBehaviour
{
    public float turnSpeed;

    private void Update()
    {
        transform.Rotate(turnSpeed, 0, 0);
    }
}
