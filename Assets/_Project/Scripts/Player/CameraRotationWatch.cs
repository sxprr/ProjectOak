using UnityEngine;

[DefaultExecutionOrder(32000)]
public class CameraRotationWatch : MonoBehaviour
{
    void LateUpdate()
    {
        float y = Mathf.DeltaAngle(0f, transform.localEulerAngles.y);
        if (Mathf.Abs(y) > 0.01f)
        {
            Debug.Log($"Camera local Y = {y} on frame {Time.frameCount}", this);
            Debug.Break(); // pauses the Editor on this frame
        }
    }
}
