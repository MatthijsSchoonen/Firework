using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private GameObject Shield;

    [SerializeField] public SpriteRenderer playerImage;
    [SerializeField] private GameObject rocketImg;

    public HealthBar healthBar;
    public bool IsAlive => healthPoints > 0;

    public int healthPoints = 3;
    private float xInput;
    private float yInput;
    private Quaternion direction;

    public bool hasAmmo = true;
    private bool hasShield = false;

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        rb.linearVelocity = new Vector2(xInput, yInput) * moveSpeed;

        Vector2 movementDirection = new Vector2(xInput, yInput);
        if (movementDirection != Vector2.zero)
        {
            direction = Quaternion.LookRotation(Vector3.forward, movementDirection);
            transform.rotation = direction;
        }
    }

    public void GiveAmmo()
    {
        hasAmmo = true;
        rocketImg.SetActive(true);
    }

    public void OnStartGameInput(InputAction.CallbackContext context)
    {
       if (context.performed)
       {
           GameManager.Instance.StartGame();
        }
    }

    public void OnPauseInput(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if(GameManager.Instance.GameRunning)
            {
                PauseUIManager.Instance.PauseGame();
            }
            else
            {
                PauseUIManager.Instance.ResumeGame();
            }
        }
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        if (!IsAlive || !GameManager.Instance.GameRunning) return;

        Vector2 input = context.ReadValue<Vector2>();
        xInput = input.x;
        yInput = input.y;
    }

    public void OnAttackInput(InputAction.CallbackContext context)
    {
        if(!IsAlive || !GameManager.Instance.GameRunning) return;

        if (context.performed && hasAmmo)
        {
            GameObject rocket = Instantiate(rocketPrefab, transform.position, direction);
            Rocket rocketScript = rocket.GetComponent<Rocket>();
            if(rocketScript != null)
            {
                rocketScript.Instantiate(direction, this.gameObject);
            }
            hasAmmo = false;
            rocketImg.SetActive(false);
        }
    }

    public void TakeDamage()
    {
        if(hasShield)
        {
            ToggleShield(false);
        }
        else if(healthPoints > 0)
        {
            healthPoints--;
            healthBar.SetHitpoints(healthPoints);
        }

        if(healthPoints <= 0)
        {
            gameObject.transform.position = new Vector3(1000, 1000, 0);
            GameManager.Instance.CheckIfGameHasShouldEnd();
        }
    }

    public void ToggleShield(bool enable)
    {
        hasShield = enable;
        Shield.SetActive(enable);
        healthBar.SetShield(enable);
    }

}
