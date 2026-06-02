using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MovingPlatform : NetworkBehaviour
{
    [SerializeField] private GameObject platform;
    [SerializeField] private float initialDelay = 2f;
    [SerializeField] private float initialReturnDelay = 2f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Transform[] movePoints;
    [SerializeField] private List<string> tags;

    private int currentPoint = 0;
    private Vector3 initialPosition;
    private Coroutine moveRoutine;
    private const float reachThreshold = 0.1f;

    private void Start()
    {
        initialPosition = platform.transform.position;
    }

    public void MoveWall()
    {
        moveRoutine = StartCoroutine(MovePlatform());
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        foreach (string tag in tags)
        {
            if (!other.CompareTag(tag))
                continue;
            
            if (moveRoutine == null)
                moveRoutine = StartCoroutine(MovePlatform());
        }
    }

    private IEnumerator MovePlatform()
    {
        if (platform == null || movePoints == null || movePoints.Length == 0)
            yield break;

        yield return new WaitForSeconds(initialDelay);
        
        while (currentPoint < movePoints.Length)
        {
            Transform target = movePoints[currentPoint];
            while (Vector2.Distance(platform.transform.position, target.position) > reachThreshold)
            {
                platform.transform.position = Vector3.MoveTowards(platform.transform.position, target.position, moveSpeed * Time.deltaTime);
                yield return null;
            }

            currentPoint++;
            yield return new WaitForSeconds(0.25f);
        }

        currentPoint = 0;
        moveRoutine = null;
        StartCoroutine(MovePlatformBackwards());
    }

    private IEnumerator MovePlatformBackwards()
    {
        if (platform == null || movePoints == null || movePoints.Length == 0)
            yield break;
        
        if (initialReturnDelay < 0f)
            yield break;

        yield return new WaitForSeconds(initialReturnDelay);

        for (int i = movePoints.Length - 1; i >= 0; i--)
        {
            Transform target = movePoints[i];
            while (Vector3.Distance(platform.transform.position, target.position) > reachThreshold)
            {
                platform.transform.position = Vector3.MoveTowards(platform.transform.position, target.position, moveSpeed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(0.25f);
        }

        // Move back to the stored original position
        while (Vector3.Distance(platform.transform.position, initialPosition) > reachThreshold)
        {
            platform.transform.position = Vector3.MoveTowards(platform.transform.position, initialPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        currentPoint = 0;
        moveRoutine = null;
    }
}
