using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class SimilarPerlinNoise : MonoBehaviour
{
    [SerializeField] private int mapSize10 = 3;
    [SerializeField] private float hilliness;
    private float realHilliness;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MakeAPerlinNoiseMap(mapSize10);
    }

    private void MakeAPerlinNoiseMap(int mapSize10)
    {
        Vector2 mapSize = new Vector2(mapSize10 * 10, mapSize10 * 10);
        Vector2[] mapVertexes = new Vector2[(mapSize10 + 1) * (mapSize10 + 1)];
        Vector2[] mapVertexDirectionVectors = new Vector2[(mapSize10 + 1) * (mapSize10 + 1)];
        realHilliness = hilliness + 6.5f;

        int index = 0;

        for (int i = 0; i <= mapSize10; i++)
        {
            for (int j = 0; j <= mapSize10; j++)
            {
                mapVertexes[index] = new Vector2(transform.position.x + 10 * i, transform.position.y + 10 * j);
                
                mapVertexDirectionVectors[index] = new Vector2(
                    Random.Range(-1f, 1f),
                    Random.Range(-1f, 1f))
                    .normalized;

                index++;
            }
        }


        
        for (int i = 0; i < mapSize10 * 10; i++)
        {
            for (int j = 0; j < mapSize10 * 10; j++)
            {
                Vector2 position = new Vector2(transform.position.x + i, transform.position.y + j);
                float totalDotProduct = 0f;
                
                for (int k = 0; k < mapVertexDirectionVectors.Length && k < mapVertexes.Length; k++)
                {
                    Vector2 toPosition = position - mapVertexes[k];

                    if (toPosition.magnitude >= realHilliness)
                    {
                        continue;
                    }

                    float dotProduct = Vector2.Dot(toPosition, mapVertexDirectionVectors[k]);
                    float weight = 1f - (toPosition.magnitude / realHilliness);

                    totalDotProduct += dotProduct * weight;
                    
                    Debug.Log($"({i}, {j})'s {k} dotProduct : {dotProduct}");
                }

                int height = (int)totalDotProduct + 10;
                
                if (height < 1)
                {
                    height = 1;
                }

                for (int l = 0; l < height; l++)
                {
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.position = new Vector3(i, l, j);
                }

                Debug.Log($"({i}, {j})'s height : {totalDotProduct}");
                Debug.LogWarning(totalDotProduct);
            }
        }
    }
}
