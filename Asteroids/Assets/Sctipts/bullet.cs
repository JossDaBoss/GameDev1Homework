using UnityEngine;

public class bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void destroy()
    {
        Destroy(gameObject, lifetime);
    }
    void Start()
    {
        destroy();
    }
        private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("astroid"))
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
