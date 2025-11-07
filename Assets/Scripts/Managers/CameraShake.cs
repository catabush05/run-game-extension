using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float shakeModifier = 10f;

    private CinemachineImpulseSource impulseSource;

    void Awake()
    {
        // Try to get existing impulse source
        impulseSource = GetComponent<CinemachineImpulseSource>();

        // If no impulse source exists, add one and configure it
        if (impulseSource == null)
        {
            impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
        }
    }
    public void TriggerShake()
    {
        if (impulseSource != null)
        {
            float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
            float shakeIntensity = (0.1f / distance) * shakeModifier;
            shakeIntensity = Mathf.Min(shakeIntensity, 0.1f);
            impulseSource.GenerateImpulse(shakeIntensity);
        }
    }
}