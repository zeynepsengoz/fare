using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float jumpForce = 20f; 
    
    public int score = 0;
    public Text scoreText;
    
    [SerializeField] private bool isGrounded = false; //
    
    public Rigidbody2D _rb;
    public SpriteRenderer _sr;

    public GameObject SplashPanel;
    public GameObject MainMenuPanel;
    public GameObject GamePanel;
    public GameObject GameOverPanel;
    public GameObject GameWinPanel;
    
    public Button StartButton;
    public Button MaınMenuButton;

    public void Start()
    {
        StartButton.onClick.AddListener(GameStart);
        MaınMenuButton.onClick.AddListener(Menu);
        
        SplashPanel.SetActive(true);
        MainMenuPanel.SetActive(false);
        GamePanel.SetActive(false);
        GameOverPanel.SetActive(false);
        GameWinPanel.SetActive(false);
    }
    

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        _rb.velocity = new Vector2(moveX * moveSpeed, _rb.velocity.y);
        
        if (moveX > 0)
        {
            _sr.flipX = false;
        }
        else
        {
            _sr.flipX = true;
        }
        

        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded) //
        {
            _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
        }
        

        if (Input.anyKeyDown && SplashPanel.activeSelf)
        {
            SplashPanel.SetActive(false);
            MainMenuPanel.SetActive(true);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Cheese"))
        {
            Destroy(other.gameObject);
            
            score++;
            scoreText.text = "Score: " + score;
        }
            

        if (other.gameObject.CompareTag("Cat"))
        {
            GameOverPanel.SetActive(true);
        }
        
        if(other.gameObject.CompareTag("Door") && score >= 10)
        {
          GameWinPanel.SetActive(true);
          GamePanel.SetActive(false);
        }
    }
    
    void GameStart()
    {
        MainMenuPanel.SetActive(false);
        GamePanel.SetActive(true);
        Time.timeScale = 1f;
    }

    void Menu()
    {
        GameOverPanel.SetActive(false);
        GamePanel.SetActive(false);
        MainMenuPanel.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 0f;
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) //yere temas ettiği anda çalışır.
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))  //yere teması bittiği anda çalışır.
        {
            isGrounded = false;
        }
    }
}

