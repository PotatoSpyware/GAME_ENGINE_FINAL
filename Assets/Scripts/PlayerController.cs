using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] Rigidbody2D rb;
    [SerializeField] GameObject refP;
    private int health = 3;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = 0;
        if (Input.GetKey(KeyCode.D))
        {
            rb.linearVelocityX += 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            rb.linearVelocityX -= 1;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        BulletSpawner.instance.SpawnBullet(refP);
    }

    public void Damage()
    {
        health--;
        if (health >= 0)
        {

        }
    }
}
