using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] float spawnRate = 1;
    [SerializeField] GameObject Meteor;

    public bool gate = true;
    float timeSinceSpawn = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timeSinceSpawn >= spawnRate && gate) {
            SpawnM();
            timeSinceSpawn = 0;
            if (spawnRate > 1f)
                spawnRate -= 0.5f;
        }
        else if (!gate){
            spawnRate = 5;
        }
        timeSinceSpawn += Time.deltaTime;
        
    }



    
    void SpawnM()
    {
        Instantiate(Meteor, new Vector3 (Random.Range(-6.5f,6.5f), 4, 0), Quaternion.identity);
    }
}
