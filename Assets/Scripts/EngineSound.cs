using UnityEngine;

public class EngineSound : MonoBehaviour
{
    [SerializeField] private AudioSource _engineSound;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _minPitch = 0.7f;
    [SerializeField] private float _maxPitch = 2.0f;
    [SerializeField] private float _maxSpeed = 15f;

    void Update()
    {
        if (_engineSound == null || _rb == null) return;

        float speedFactor = _rb.linearVelocity.magnitude / _maxSpeed;
        _engineSound.pitch = Mathf.Lerp(_minPitch, _maxPitch, speedFactor);

        if (!_engineSound.isPlaying && _rb.linearVelocity.magnitude > 0.5f)
            _engineSound.Play();
        else if (_engineSound.isPlaying && _rb.linearVelocity.magnitude < 0.1f)
            _engineSound.Stop();
    }
}