using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HorizontalInput = 0;
        rb = GetComponent<Rigidbody2D>();
    }
    public float HorizontalInput;
    private Rigidbody2D rb;

    
    
void GraplingHook()
{
    float angleToMouse = Mathf.Atan2(Camera.main.ScreenToWorldPoint(Input.mousePosition).y - transform.position.y, Camera.main.ScreenToWorldPoint(Input.mousePosition).x - transform.position.x) * Mathf.Rad2Deg;
    Vector3 trajectory = new Vector3(Mathf.Cos(angleToMouse * Mathf.Deg2Rad), Mathf.Sin(angleToMouse * Mathf.Deg2Rad), 0);
    RaycastHit2D hit = Physics2D.Raycast(transform.position, trajectory, 14f, LayerMask.GetMask("HookLayer"));
    if (Input.GetMouseButtonDown(0) && hit.collider != null)
    {
        rb.AddForce(trajectory * 17f, ForceMode2D.Impulse);
    }
}

    // Update is called once per frame
    void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.left * HorizontalInput * Time.deltaTime * 7f);
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            rb.AddForce(Vector2.up * 10f, ForceMode2D.Impulse);
        }
        GraplingHook();
    }
}
