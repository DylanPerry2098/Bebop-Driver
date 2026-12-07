using UnityEngine;

public class BeatLineBehavior : MonoBehaviour
{
    public Store store;
    [Header("Movement")]
    public float speed = 10f;
    public float travelDistance = 50f;

    private float distanceTravelled;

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
}
