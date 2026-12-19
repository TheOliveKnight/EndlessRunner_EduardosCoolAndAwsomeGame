using UnityEngine;

public class OrbComponents : MonoBehaviour
{
    // Made public so PlayerController can read the enum directly if needed
    public enum OrbState
    {
        MOVING_Activated,
        MOVING_Deactivated,
        DELETING,
        IDLE
    }

    [Header("Orb Settings")]
    [SerializeField] protected float currentJumpBoost = 15f;
    
    // Public state & properties for the Player to check
    public OrbState currentState = OrbState.MOVING_Activated;
    public bool Active = true;

    public float CurrentJumpBoost => currentJumpBoost;

    void Start()
    {
        currentState = OrbState.MOVING_Activated;
        Active = true;
    }

    void Update()
    {
        // Transition to IDLE if Game Over
        if (GameManager.Instance != null && GameManager.Instance.gameOver)
        {
            if (currentState == OrbState.MOVING_Activated || currentState == OrbState.MOVING_Deactivated)
            {
                currentState = OrbState.IDLE;
            }
        }

        // State Machine Execution (scrolling is handled by your MoveLeft script)
        switch (currentState)
        {
            case OrbState.MOVING_Activated:
                Active = true;
                break;

            case OrbState.MOVING_Deactivated:
                Active = false;
                break;

            case OrbState.DELETING:
                Destroy(gameObject);
                break;

            case OrbState.IDLE:
                // Do nothing
                break;
        }
    }

    /// <summary>
    /// Called by PlayerController when the player clicks/jumps while in range of this orb.
    /// Deactivates the orb and returns the jump boost force.
    /// </summary>
    public float UseOrb()
    {
        if (currentState == OrbState.MOVING_Activated && Active)
        {
            currentState = OrbState.MOVING_Deactivated;
            Active = false;
            return currentJumpBoost;
        }
        return 0f;
    }

    /// <summary>
    /// Deactivates the orb directly without returning a boost value.
    /// </summary>
    public void DeactivateOrb()
    {
        if (currentState == OrbState.MOVING_Activated)
        {
            currentState = OrbState.MOVING_Deactivated;
            Active = false;
        }
    }

    /// <summary>
    /// Transitions back to MOVING_Activated (per FSM spec, not intended for normal play).
    /// </summary>
    public void ActivateOrb()
    {
        if (currentState == OrbState.MOVING_Deactivated)
        {
            currentState = OrbState.MOVING_Activated;
            Active = true;
        }
    }
}