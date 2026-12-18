using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocityY = speed;
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocityY != speed)
        {
            rb.linearVelocityY = speed;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerController>().Damage();
            //gameObject.SetActive(false);
        }
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Test");
            collision.gameObject.GetComponent<Enemy>().Damage();
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log(collision.gameObject.name);
        }
    }
}
