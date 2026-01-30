using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class CatController : MonoBehaviour
{
    
  public Rigidbody2D _rb;
  public Rigidbody2D _rb2;
  
  public SpriteRenderer _spr;
  public SpriteRenderer _spr2;
  
  public GameObject cat;
  public GameObject cat2;
  
  public float catSpeed = 20;
  public float cat2Speed = 10;
  
  public bool mars = false;
  public bool mars2 = false;
    
    void Update()
    {
        if(mars == false)
        {
          _rb.velocity = new Vector2(-catSpeed, _rb.velocity.y); 
          _spr.flipX = false;
        }

        if (cat.transform.position.x <= -4 )
        {
             mars = true;
            _rb.velocity = new Vector2(catSpeed, _rb.velocity.y);
            _spr.flipX = true;
        }

        if (cat.transform.position.x >= 46)
        {
            mars = true;
            _rb.velocity = new Vector2(-catSpeed, _rb.velocity.y);
            _spr.flipX = false;
        }
        

        if (mars2 == false)
        {
            _rb2.velocity = new Vector2(-cat2Speed, _rb2.velocity.y);
            _spr2.flipX = false;
        }

        if (cat2.transform.position.x <= 3)
        {
            mars2 = true;
            _rb2.velocity = new Vector2(cat2Speed, _rb2.velocity.y);
            _spr2.flipX = true;
        }

        if (cat2.transform.position.x >= 19)
        {
            mars2 = true;
            _rb2.velocity = new Vector2(-cat2Speed, _rb2.velocity.y);
            _spr2.flipX = false;
        }
    }
}
// bu bir denemedir
// aaaaaaaaa