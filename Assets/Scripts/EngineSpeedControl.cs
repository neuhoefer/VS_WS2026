using System;
using UnityEngine;
using UnityEngine.UI;

public class EngineSpeedControl : MonoBehaviour
{
    [SerializeField] private Engine _engine;

    private void Start()
    {
        Slider slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(TaskOnValueChanged);
        slider.SetValueWithoutNotify(_engine.GetNormalizedRPM());
    }

    private void TaskOnValueChanged(float value)
    {
        _engine.SetNormalizedRPM(value);
    }
}
