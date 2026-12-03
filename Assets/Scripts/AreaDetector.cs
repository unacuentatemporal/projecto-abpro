using UnityEngine;

public class CollisionArea : MonoBehaviour
{
    
    public Collider2D objectCollision;
    void Start()
    {
        objectCollision.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objectCollision.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objectCollision.enabled = false;
        }
    }
}