using UnityEngine;

public class Loadmeter : MonoBehaviour
{
    private const float MAX_LOAD = 100.0f;
    private const float ZERO_LOAD_ANGLE = 90.0f;
    private const float MAX_LOAD_ANGLE = -90.0f;

    [SerializeField] private Engine _engine;
    [SerializeField] private Transform _needle;

    private void FixedUpdate()
    {
        float load = _engine.LoadInPercent;
        _needle.eulerAngles = new Vector3(0, 0, Mathf.Lerp(ZERO_LOAD_ANGLE, MAX_LOAD_ANGLE, load / MAX_LOAD));
    }
}
