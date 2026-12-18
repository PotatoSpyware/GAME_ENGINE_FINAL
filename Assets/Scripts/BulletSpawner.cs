using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public static BulletSpawner instance;
    [SerializeField] GameObject bullet;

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
        
    }

    public void SpawnBullet(GameObject refP)
    {
        Instantiate(bullet, refP.transform);
    }
}
