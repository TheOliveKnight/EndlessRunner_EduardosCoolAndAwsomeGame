using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpForce, gravityModifier;
    [SerializeField] private ParticleSystem explosionParticle, dirtParticle;
    [SerializeField] private AudioClip crashSound;
    public Animator playerAnimator;
    private AudioSource playerAudio;
    private Rigidbody playerRb;
    private bool isOnGround;
    private float animationSpeed;
    [SerializeField] private MeshRenderer playerMesh;

    // Tracks the orb the player is currently in range of
    private OrbComponents currentOrb;

    void Start()
    {
        
        playerRb = GetComponent<Rigidbody>();
        playerAnimator = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        isOnGround = true;
        Physics.gravity *= gravityModifier;
        animationSpeed = playerAnimator.GetFloat("Speed_f");
        playerAnimator.SetFloat("Speed_f", 0);
    }

    void Update()
    {
        if (GameManager.Instance.gameOver)
        {
            dirtParticle.Stop();
        }
        if (playerAnimator != null && !GameManager.Instance.gameOver)
        {
            // Debug.Log($"Animator IsGroundedBro: {playerAnimator.GetBool("IsGroundedBro")}");
        }
        if (GameManager.Instance.startGame)
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        GameManager.Instance.startGame = false;
        isOnGround = true;
        dirtParticle.Play();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        Debug.Log($"[OnJump Triggered] Phase: {ctx.phase} | isOnGround: {isOnGround} | inOrbRange: {currentOrb != null} | gameOver: {GameManager.Instance.gameOver}");

        if (ctx.started && !GameManager.Instance.gameOver)
        {
            // 1. Check Orb Jump FIRST (if in range and the orb is active)
            if (currentOrb != null && currentOrb.currentState == OrbComponents.OrbState.MOVING_Activated && currentOrb.Active)
            {
                // Tell the orb to deactivate and get its boost force
                float boostForce = currentOrb.UseOrb();

                // Reset vertical velocity so falling speed doesn't eat the jump boost
                Vector3 vel = playerRb.linearVelocity;
                vel.y = 0f;
                playerRb.linearVelocity = vel;

                playerRb.AddForce(Vector3.up * boostForce, ForceMode.Impulse);
                isOnGround = false;
                playerAnimator.SetBool("IsGroundedBro", false);
                dirtParticle.Stop();

                Debug.Log($"[OnJump Success - ORB] Deactivated orb and applied boost: {boostForce}");
            }
            // 2. Otherwise, do a normal ground jump if on the ground
            else if (isOnGround)
            {
                playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isOnGround = false;
                playerAnimator.SetBool("IsGroundedBro", false);
                dirtParticle.Stop();

                Debug.Log("[OnJump Success - GROUND] Applied normal jump impulse.");
            }
            else
            {
                Debug.LogWarning($"[OnJump Blocked] Failed check -> isOnGround: {isOnGround}, inOrbRange: {currentOrb != null}");
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Ground" && !GameManager.Instance.gameOver)
        {
            playerAnimator.SetBool("IsGroundedBro", true);
            isOnGround = true;
            dirtParticle.Play();
        }

        if (collision.gameObject.CompareTag("Obsticale"))
        {
            dirtParticle.Stop();
            playerAnimator.SetBool("PlayAnimation", false);
            explosionParticle.Play();
            playerAudio.PlayOneShot(crashSound, 1.0f);
            if (playerMesh != null)
            {
                playerMesh.enabled = false;
            }
            playerAnimator.SetBool("AnimatorGameOver", true);
            UIManager.Instance.GameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Scoreable"))
        {
            Debug.Log("Received a Score");
            UIManager.Instance.UpdateScore(5);
        }

        // Detect entering an Orb's trigger range
        if (other.gameObject.CompareTag("Yellow-Orb"))
        {
            OrbComponents orb = other.GetComponent<OrbComponents>();
            if (orb != null)
            {
                currentOrb = orb;
                Debug.Log($"Entered Orb range. Active: {orb.Active} | State: {orb.currentState}");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Clear the reference when leaving the Orb's range
        if (other.gameObject.CompareTag("Yellow-Orb"))
        {
            OrbComponents orb = other.GetComponent<OrbComponents>();
            if (orb != null && currentOrb == orb)
            {
                currentOrb = null;
                Debug.Log("Exited Orb range.");
            }
        }
    }
}