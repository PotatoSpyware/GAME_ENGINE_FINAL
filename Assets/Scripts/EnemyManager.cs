using Unity.Hierarchy;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    [SerializeField] BoxCollider2D enemies;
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
        Renderer[] children = GetComponentsInChildren<Renderer>();
        Bounds newBounds = children[0].bounds;
        foreach(Renderer rend in children)
        {
            newBounds.Encapsulate(rend.bounds);
        }
        //enemies.bounds = newBounds;
        enemies.size = newBounds.size;
        enemies.offset = newBounds.center - gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (direction)
        {
            Debug.Log("Right");
            transform.position = new Vector3(transform.position.x + (.01f * speed), transform.position.y, transform.position.z) ;
        }
        else
        {
            Debug.Log("Left");
            transform.position = new Vector3(transform.position.x - (.01f * speed), transform.position.y, transform.position.z);
        }
    }

    public void UpdateCollider()
    {
        Renderer[] children = GetComponentsInChildren<Renderer>();
        Bounds newBounds = children[0].bounds;
        foreach (Renderer rend in children)
        {
            newBounds.Encapsulate(rend.bounds);
        }
        //enemies.bounds = newBounds;
        enemies.size = newBounds.size;
        enemies.offset = newBounds.center - gameObject.transform.position;
    }

    public void SwitchDirection()
    {
        direction = !direction;

        transform.position = new Vector3(transform.position.x, transform.position.y - (.01f * speed), transform.position.z);
    }
}
