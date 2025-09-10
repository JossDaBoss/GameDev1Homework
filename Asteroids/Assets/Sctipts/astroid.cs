using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class astroid : MonoBehaviour
{
    public GameNum gn;
    
    public int size = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
    // Scale based on the size.
    transform.localScale = 0.25f * size * Vector3.one;
    
    // Add movement, bigger asteroids are slower.
    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    Vector2 direction = new Vector2(Random.value, Random.value).normalized;
    float spawnSpeed = Random.Range(3f - size, 1f - size);
    rb.AddForce(direction * spawnSpeed, ForceMode2D.Impulse);
        gn.asteroidCount++;
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("bullet"))
        {
            gn.asteroidCount--;
            Destroy(gameObject);
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
