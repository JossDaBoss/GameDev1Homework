using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroidPrefab;
    public GameNum gn;
    
    
    private int level = 0;
    // Start is called 
    // once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int asteroidCount = gn.asteroidCount;
        gn.asteroidCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        int asteroidCount = gn.asteroidCount;
        
        if (asteroidCount == 0)
        {
            level++;
            int numAsteroids = 2 + (2 * level);
            for (int i = 0; i < numAsteroids; i++)
            {
                SpawnAstroid();
            }
        }
    }

    private void SpawnAstroid()
    {
        float offset = Random.Range(0f, 1f);
        Vector2 viewportSpawnPosition = Vector2.zero;

            int edge = Random.Range(0, 4);
        if (edge == 0)
        {
            viewportSpawnPosition = new Vector2(offset, 0);
        }
        else if (edge == 1)
        {
            viewportSpawnPosition = new Vector2(offset, 1);
        }
        else if (edge == 2)
        {
            viewportSpawnPosition = new Vector2(0, offset);
        }
        else if (edge == 3)
        {
            viewportSpawnPosition = new Vector2(1, offset);
        }

        Vector2 worldSpawnPosition = Camera.main.ViewportToWorldPoint(viewportSpawnPosition);

        GameObject asr = Instantiate(asteroidPrefab, worldSpawnPosition, Quaternion.identity);
    }
}
