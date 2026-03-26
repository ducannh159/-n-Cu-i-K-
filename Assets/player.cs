using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;

    public float movement;
    public float speed = 5f;
    public float jumpHeight = 7f;

    public bool isGround;
    private bool facingRight = true;

    public int appleCount = 0;
    public Text appleText;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    // ===== THÊM SKIN =====
    public SpriteRenderer spriteRenderer;
    public Sprite[] skins;

    void Start()
    {
        // load skin đã chọn
        int skinIndex = PlayerPrefs.GetInt("Skin", 0);

        if (skins.Length > 0 && spriteRenderer != null)
        {
            spriteRenderer.sprite = skins[skinIndex];
        }
    }

    void Update()
    {
        movement = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(movement * speed, rb.velocity.y);

        Flip();

        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            Jump();
            animator.SetBool("jump", true);
            isGround = false;
        }

        animator.SetFloat("run", movement != 0 ? 1f : 0f);
    }

    void Flip()
    {
        if (movement < 0 && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0 && !facingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isGround = true;
            animator.SetBool("jump", false);
        }

        if (col.gameObject.CompareTag("Saw"))
        {
            Die();
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // 🍎 ăn táo
        if (col.CompareTag("Apple"))
        {
            appleCount++;
            if (appleText != null)
                appleText.text = appleCount.ToString();

            Destroy(col.gameObject);
        }

        // 🏆 thắng
        if (col.CompareTag("Cup"))
        {
            Win();
        }
    }

    void Die()
    {
        Debug.Log("Player Died.");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    void Win()
    {
        Debug.Log("YOU WIN!");

        if (winPanel != null)
            winPanel.SetActive(true);

        Time.timeScale = 1f;
        Invoke(nameof(GoMenu), 2f);
    }

    void GoMenu()
    {
        Debug.Log("GO MENU");

        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Menu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}