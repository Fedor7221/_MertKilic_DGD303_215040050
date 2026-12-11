
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Controller : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private float moveInput;
    private float speed = 10f;
    public GameObject chTrail;
    public float trailDuration = 3f;
    public ParticleSystem normaljumpParticle;
    public ParticleSystem fanjumpParticle;
    private bool isStarted = false;
    private float topScore = 0.0f;

    public Text scoreText;
    public Text startText;

    private int playerLives = 3;
    public Image[] hearts;

    private Transform lastPlatform;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.gravityScale = 0;
        rb2d.linearVelocity = Vector3.zero;
        chTrail = transform.Find("VFX_FanJumpChTrail").gameObject;
        UpdateHeartsUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isStarted == false)
        {
            isStarted = true;
            startText.gameObject.SetActive(false);
            rb2d.gravityScale = 5f;
        }

        if (isStarted == true)
        {
            if (moveInput < 0)
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }

            if (rb2d.linearVelocity.y > 0 && transform.position.y > topScore)
            {
                topScore = transform.position.y;
            }

            scoreText.text = "Score: " + Mathf.Round(topScore).ToString();

            if (transform.position.y + 30 < topScore)
            {
                Debug.Log("Player Fell!");
                PlayerFell();
            }
        }
    }

    void FixedUpdate()
    {
        if (isStarted == true)
        {
            moveInput = Input.GetAxis("Horizontal");
            rb2d.linearVelocity = new Vector2(moveInput * speed, rb2d.linearVelocity.y);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Platform"))
    {
        lastPlatform = collision.transform;

        Debug.Log("Last Platform Updated: " + lastPlatform.position);

        ContactPoint2D contact = collision.GetContact(0);

        ParticleSystem newParticle = Instantiate(
            normaljumpParticle,
            contact.point,
            Quaternion.FromToRotation(Vector3.up, contact.normal)
        );

        newParticle.Play();

        Destroy(newParticle.gameObject, newParticle.main.duration + newParticle.main.startLifetime.constantMax);
    }
    
    if (collision.gameObject.CompareTag("FanPlatform"))
    {
        lastPlatform = collision.transform;
        StartCoroutine(ActivateTrail());
        Debug.Log("Last Platform Updated: " + lastPlatform.position);

        ContactPoint2D contact = collision.GetContact(0);

        ParticleSystem newParticle = Instantiate(
            fanjumpParticle,
            contact.point,
            Quaternion.FromToRotation(Vector3.up, contact.normal)
        );

        newParticle.Play();
        
        Destroy(newParticle.gameObject, newParticle.main.duration + newParticle.main.startLifetime.constantMax);
    }
}

    void PlayerFell()
    {
        playerLives--;
        UpdateHeartsUI();

        if (playerLives <= 0)
        {
            Debug.Log("Game Over - Going to Menu");
            SceneManager.LoadScene("Menu");
        }
        else if (lastPlatform != null)
        {
            transform.position = new Vector3(
                lastPlatform.position.x,
                lastPlatform.position.y + 1,
                transform.position.z
            );

            rb2d.linearVelocity = Vector3.zero;
        }
        else
        {
            Debug.LogWarning("No Last Platform Found!");
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < playerLives;
        }
    }

    IEnumerator ActivateTrail()
    {
        chTrail.SetActive(true);

        yield return new WaitForSeconds(trailDuration);

        chTrail.SetActive(false);
    }
    
}
