using UnityEngine;
using Unity.Cinemachine;

public class PlayerCollisionHandler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeedAmount = -2f;

    const string hitString = "Hit";
    float cooldownTimer = 0f;

    LevelGenerator levelGenerator;
    CameraShake cameraShake;

    void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
        cameraShake = FindFirstObjectByType<CinemachineCamera>()?.GetComponent<CameraShake>();
        if (cameraShake == null)
        {
            Debug.LogWarning("CameraShake component not found on Virtual Camera!");
        }
    }

    void Update()
    {
        cooldownTimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other)
    {
        if (cooldownTimer < collisionCooldown) return;

        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
        animator.SetTrigger(hitString);
        cooldownTimer = 0f;

        // Trigger camera shake
        if (cameraShake != null)
        {
            cameraShake.TriggerShake();
        }
    }
}
