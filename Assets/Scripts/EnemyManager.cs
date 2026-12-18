using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    [SerializeField] Collider2D enemies;
    bool direction = true;
    [SerializeField] float speed = 2f;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (direction)
        {
            transform.position = new Vector3(transform.position.x + (.01f * speed), transform.position.y, transform.position.z) ;
        }
        else
        {
            transform.position = new Vector3(transform.position.x - (.01f * speed), transform.position.y, transform.position.z) ;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bounds"))
        {
            direction = !direction;
            transform.position = new Vector3(transform.position.x, transform.position.y - (.01f * speed), transform.position.z);
        }
    }

    public void UpdateCollider()
    {

    }
}
