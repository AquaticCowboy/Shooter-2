using UnityEngine;

public class meteorScript : MonoBehaviour
{
    [SerializeField] int Speed = 1;

    PlayerLogic Player;
    GameManager Manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = FindAnyObjectByType<PlayerLogic>();
        Manager = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * Speed * Time.deltaTime);

        if(transform.position.y < -3)
        {
            Manager.GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
        Manager.Score = 10;
    }
}
