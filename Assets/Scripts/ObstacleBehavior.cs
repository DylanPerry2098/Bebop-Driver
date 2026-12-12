using System;
using UnityEngine;

public class ObstacleBehavior : MonoBehaviour
{
    private Store store;
    [Header("Movement")]
    public float speed = 10f;
    public float travelDistance = 50f;

    private float distanceTravelled;

    private void Start()
    {
        store = GameObject.FindGameObjectWithTag("RhythmLogic").GetComponent<Store>();
    }

    private void OnEnable()
    {
        Store.updateLevel += OnUpdateLevel;
    }

    private void OnDisable()
    {
        Store.updateLevel -= OnUpdateLevel;
    }
    
    void OnUpdateLevel()
    {
        float movement = speed * Time.deltaTime;

        transform.Translate(
            Vector3.back * movement,
            Space.World
        );

        distanceTravelled += movement;

        if (distanceTravelled >= travelDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Obstacle collided with: " + other.gameObject.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit an obstacle!");
            Debug.Log(ScoreManager.instance);
            store.EmitCarCollision();
            ScoreManager.instance.DecreaseScore();
        }
    }
}
