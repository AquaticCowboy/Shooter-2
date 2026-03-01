using UnityEngine;

public class laserScript : MonoBehaviour
{
    [SerializeField] float lifespan = 1.0f;
    [SerializeField] float laserSpeed = 1.0f;
    float age = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * laserSpeed * Time.deltaTime);
        age += Time.deltaTime;
        if (age >= lifespan)
        {
            Destroy(gameObject);
        }
    }
}
