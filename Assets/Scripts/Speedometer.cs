using UnityEngine;

public class Speedometer : MonoBehaviour
{
    private const float MAX_SPEED = 10.0f;
    private const float MIN_SPEED_ANGLE = 90.0f;
    private const float MAX_SPEED_ANGLE = -90.0f;
    
    [SerializeField] private HydraulicDrive _drive;
    [SerializeField] private Transform _needle;

    private SmoothTool _smoothTool = new SmoothTool(10);

    private void FixedUpdate()
    {
        //float speed = _drive.GetCurrentSpeedMS() * 3.6f;
        float speed = _smoothTool.SmoothValue(_drive.GetCurrentSpeedMS() * 3.6f);
        _needle.eulerAngles = new Vector3(0f, 0f, Mathf.Lerp(MIN_SPEED_ANGLE, MAX_SPEED_ANGLE, speed / MAX_SPEED));
    }

}
