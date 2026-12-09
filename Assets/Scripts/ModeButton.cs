using System;
using UnityEngine;
using UnityEngine.UI;

public class ModeButton : MonoBehaviour
{

    [SerializeField] private GameObject _droneView;

    private void Awake()
    {
        //_droneView.SetActive(false);
        GetComponent<Button>().onClick.AddListener(TaskOnClick);
    }

    private void TaskOnClick()
    {
        _droneView.SetActive(!_droneView.activeSelf);
    }
}
