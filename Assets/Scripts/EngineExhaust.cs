using UnityEngine;

public class EngineExhaust : MonoBehaviour
{
    private Engine _engine;

    [SerializeField] private ParticleSystem _exhaustStream;

    private void Awake()
    {
        _engine = GetComponent<Engine>();
    }

    private void Update()
    {
        if (_engine.PowerOn)
        {
            if (!_exhaustStream.isEmitting)
                _exhaustStream.Play(true);
            ParticleSystem.MainModule main = _exhaustStream.main;
            main.startLifetime = 5.0f + _engine.GetNormalizedRPM() * 5.0f;
        }
        else if (_exhaustStream.isPlaying)
            _exhaustStream.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
