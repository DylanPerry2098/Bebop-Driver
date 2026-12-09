using System;
using System.Collections;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Dependencies")]
    public Store store;
    public InputHandler inputHandler;
    [Header("Speed")]
    public float speed = 5f;
    [Min(0.01f)]
    public float moveSpeed = 12f;
    [Header("Distance")]
    public float laneDistance = 2f;
    [Header("Lane")]
    public int maxLane = 2;
    private int currentLane = 1;
    
    private bool isLerping = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        // This will be changed to include the judge's input
        // Beat has to be approved by judge, event to change lane sent out
        Store.changeLaneEvent += OnChangeLaneEvent;
        Store.slideInputEvent += OnSlideInputEvent;
        // Store.slideInputEvent += ChangeLane; // Debug
    }
    
    void OnChangeLaneEvent(int input)
    {
        ChangeLane(input);
    }

    void OnSlideInputEvent(int input)
    {
        CanChangeLane(input);
    }

    void OnDisable()
    {
        Store.changeLaneEvent -= OnChangeLaneEvent;
        Store.slideInputEvent -= OnSlideInputEvent;
    }

    public bool CanChangeLane(int input)
    {
        int targetLane = currentLane + input;
        bool canChangeLane = !isLerping && targetLane >= 0 && targetLane < maxLane; ;
        store.SetCanChangeLane(canChangeLane);
        return canChangeLane;
    }
    
    

    // Called by Store event
    void ChangeLane(int input)
    {
        int targetLane = currentLane + input;
        if (isLerping || targetLane < 0 || targetLane >= maxLane)
        {
            return;
        }

        if (moveSpeed <= 0f)
        {
            Debug.LogError("Move speed must be greater than zero.", this);
            return;
        }

        currentLane = targetLane;

        float targetX = (currentLane - 1) * laneDistance;
        
        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );

        StartCoroutine(LerpCar(targetPosition));
    }

    IEnumerator LerpCar(Vector3 targetPosition)
    {
        isLerping = true;
        Vector3 startPosition = transform.position;
        float lerpTime = Vector3.Distance(startPosition, targetPosition) / moveSpeed;
        float timeElapsed = 0f;
        
        while (timeElapsed < lerpTime)
        {
            timeElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(timeElapsed / lerpTime);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            
            yield return null;
        }

        transform.position = targetPosition;
        isLerping = false;
    }
}
