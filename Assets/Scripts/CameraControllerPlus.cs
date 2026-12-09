using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControllerPlus : MonoBehaviour
{
    private enum CameraMode { Follow, Driver, OrbitAndZoom }

    [Space(20)]
    [SerializeField] private GameObject _target;
    [SerializeField] private CameraMode _mode;

    [Header("Follow Mode")]
    [SerializeField] private Vector3 _offset = new Vector3(0f, 2f, -4f);

    [Header("Driver Mode")]
    [SerializeField] private Vector3 _driverHeadOffset = new Vector3(0f, 1.5f, -0.5f);

    [Header("Orbit and Zoom Mode")]
    [SerializeField] private float _orbitSpeed = 100.0f;
    [SerializeField] private float _orbitDamping = 0.5f;
    [SerializeField] private float _zoomSpeed = 1.0f;
    [SerializeField] private float _zoomMinDistance = 2.0f;
    [SerializeField] private float _zoomMaxDistance = 15.0f;

    [Header("Input Actions")]
    [SerializeField] private InputAction _cycleModeAction;
    [SerializeField] private InputAction _orbitAction;
    [SerializeField] private InputAction _orbitButtonAction;
    [SerializeField] private InputAction _zoomAction;

    private float _currentYaw;
    private float _currentPitch;
    private float _targetYaw;
    private float _targetPitch;
    private float _currentDistance;
    private const float MinYAngle = 0.0f;

    private void Awake()
    {
        Vector3 angles = Quaternion.LookRotation(-_offset).eulerAngles;
        _currentYaw = angles.y;
        _currentPitch = angles.x;
        _targetYaw = _currentYaw;
        _targetPitch = _currentPitch;
        _currentDistance = _offset.magnitude;

        _mode = CameraMode.OrbitAndZoom;
    }

    private void OnEnable()
    {
        _cycleModeAction.performed += _ => CycleMode();
        _cycleModeAction.Enable();
        _orbitAction.Enable();
        _orbitButtonAction.Enable();
        _zoomAction.Enable();
    }

    private void OnDisable()
    {
        _cycleModeAction.performed -= _ => CycleMode();
        _cycleModeAction.Disable();
        _orbitAction.Disable();
        _orbitButtonAction.Disable();
        _zoomAction.Disable();
    }

    private void CycleMode()
    {
        int nextIndex = (int)_mode + 1;
        int maxIndex = System.Enum.GetValues(typeof(CameraMode)).Length;
        if (nextIndex >= maxIndex)
            nextIndex = 0;
        _mode = (CameraMode)nextIndex;
    }

    private void FixedUpdate()
    {
        if (_target == null)
        {
            Debug.LogError("CameraController: Target is not assigned.");
            return;
        }

        switch (_mode)
        {
            case CameraMode.Follow:
                UpdateFollowCamera();
                break;
            case CameraMode.Driver:
                UpdateDriverCamera();
                break;
            case CameraMode.OrbitAndZoom:
                if (_orbitButtonAction.IsPressed())
                    HandleOrbitInput();
                HandleZoomInput();
                UpdateOrbitAndZoomCamera();
                break;
        }
    }

    private void HandleOrbitInput()
    {
        Vector2 delta = _orbitAction.ReadValue<Vector2>();
        _targetYaw += delta.x * _orbitSpeed * Time.deltaTime;
        _targetPitch -= delta.y * _orbitSpeed * Time.deltaTime;
        _targetPitch = Mathf.Max(_targetPitch, MinYAngle);
    }

    private void HandleZoomInput()
    {
        float scroll = _zoomAction.ReadValue<Vector2>().y;
        _currentDistance = Mathf.Clamp(
            _currentDistance - scroll * _zoomSpeed,
            _zoomMinDistance,
            _zoomMaxDistance
        );
    }

    private void UpdateFollowCamera()
    {
        transform.position = _target.transform.TransformPoint(_offset);
        Vector3 direction = _target.transform.position - transform.position;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    private void UpdateDriverCamera()
    {
        transform.position = _target.transform.TransformPoint(_driverHeadOffset);
        transform.rotation = _target.transform.rotation;
    }

    private void UpdateOrbitAndZoomCamera()
    {
        if (_orbitDamping <= 0.0f)
            _orbitDamping = 0.01f;

        _currentYaw = Mathf.LerpAngle(_currentYaw, _targetYaw, Time.deltaTime / _orbitDamping);
        _currentPitch = Mathf.LerpAngle(_currentPitch, _targetPitch, Time.deltaTime / _orbitDamping);

        Quaternion rotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
        Vector3 offsetDirection = rotation * Vector3.back;
        transform.position = _target.transform.position + offsetDirection * _currentDistance;
        transform.LookAt(_target.transform.position);
    }
}