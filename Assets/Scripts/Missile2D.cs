using UnityEngine;
using UnityEngine.Rendering;

    [RequireComponent(typeof(Rigidbody2D))]
public class Missile2D : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] string filterTag = "";

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(transform.right * speed, ForceMode2D.Impulse);
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (string.IsNullOrEmpty(filterTag) || collision.CompareTag(filterTag))
        {
            Destroy(collision.gameObject);  
        }
    }
}
