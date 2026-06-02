using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MovingPlatformStayMultiplayer : NetworkBehaviour
{
    [SerializeField] private GameObject platform;
    [SerializeField] private float initialDelay = 0.2f;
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        foreach (string tag in tags)
        {
            if (other.CompareTag(tag))
            {
                RequestMovementServerRpc(true);
                break;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        foreach (string tag in tags)
        {
            if (other.CompareTag(tag))
            {
                RequestMovementServerRpc(false);
                break;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestMovementServerRpc(bool isMovingForward)
    {
        HandleMovementClientRpc(isMovingForward);
    }

    [ClientRpc]
    private void HandleMovementClientRpc(bool isMovingForward)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        // Optional: ensure the platform is actually active locally before moving 
        if (platform != null && platform.activeInHierarchy)
        {
            moveRoutine = StartCoroutine(MoveRoutine(isMovingForward));
        }
    }

    private IEnumerator MoveRoutine(bool isMovingForward)
    {
        if (platform == null || movePoints == null || movePoints.Length == 0)
            yield break;

        if (isMovingForward)
            yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            Vector3 targetPosition = isMovingForward
                ? movePoints[currentPoint].position
                : (currentPoint == 0 ? initialPosition : movePoints[currentPoint - 1].position);

            while (Vector3.Distance(platform.transform.position, targetPosition) > reachThreshold)
            {
                platform.transform.position = Vector3.MoveTowards(
                    platform.transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime);
                yield return null;
            }

            if (isMovingForward)
            {
                if (currentPoint < movePoints.Length - 1)
                {
                    currentPoint++;
                    yield return new WaitForSeconds(0.25f);
                }
                else
                    break;
            }
            else
            {
                if (currentPoint > 0)
                {
                    currentPoint--;
                    yield return new WaitForSeconds(0.25f);
                }
                else
                    break;
            }
        }
        moveRoutine = null;
    }
}
