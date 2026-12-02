using System;
using UnityEngine;
using UnityEngine.UI;

public class KeySwitch : MonoBehaviour
{
    [SerializeField] private Engine _engine;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(TaskOnClick);
        SetButtonRotation();
    }

    private void TaskOnClick()
    {
        _engine.PowerOn = !_engine.PowerOn;
        SetButtonRotation();
    }

    private void SetButtonRotation()
    {
        float zRotation = _engine.PowerOn ? -30f : 0f;
        transform.eulerAngles = new Vector3(0f, 0f, zRotation);
    }
}
