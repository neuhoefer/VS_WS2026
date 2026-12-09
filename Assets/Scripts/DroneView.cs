using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DroneView : MonoBehaviour
{
    [SerializeField] private Camera _droneCamera;
    [SerializeField] private Transform _destination;
    [SerializeField] private MeshCollider _groundCollider;
    [SerializeField] private InputAction _clickAction;

    private RectTransform _rectTransform;
    private Vector2 _droneViewMousePos;
    private RawImage _rawImage;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _rawImage = GetComponent<RawImage>();
    }

    private void OnEnable()
    {
        _clickAction.Enable();
        _clickAction.performed += OnClick;
    }

    private void OnDisable()
    {
        _clickAction.Disable();
        _clickAction.performed -= OnClick;
    }

    private void OnClick(InputAction.CallbackContext context)
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        //print("Mouse position: " + mousePosition.x + " || " +  mousePosition.y);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform, mousePosition, null, out _droneViewMousePos);
        //print("Rectangle coordinates: " + _droneViewMousePos.x + " || " + _droneViewMousePos.y);

        _droneViewMousePos.x = (_droneViewMousePos.x / _rectTransform.rect.width) + _rectTransform.pivot.x;
        _droneViewMousePos.y = (_droneViewMousePos.y / _rectTransform.rect.height) + _rectTransform.pivot.y;
        //print("Viewport coordinates: " + _droneViewMousePos.x + " || " + _droneViewMousePos.y);

        _droneViewMousePos.x += _rawImage.uvRect.x;
        _droneViewMousePos.x *= _rawImage.uvRect.width;
        //print("Adjusted viewport coordinates: " + _droneViewMousePos.x + " || " + _droneViewMousePos.y);

        if (_droneViewMousePos is { x: >= 0f and <= 1f, y: >= 0f and <= 1f })
        {
            Ray ray = _droneCamera.ViewportPointToRay(_droneViewMousePos);
            _groundCollider.Raycast(ray, out RaycastHit raycastHit, 20f);
            _destination.position = raycastHit.point;
        }
    }
}
