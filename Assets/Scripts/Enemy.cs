using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void Damage()
    {
        Debug.Log("Hit");
        Destroy(GetComponent<Renderer>());
        EnemyManager.instance.UpdateCollider();
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Bounds")
        {
            EnemyManager.instance.SwitchDirection();
        }
    }
}
