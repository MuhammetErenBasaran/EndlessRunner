using UnityEngine;
using System.Collections.Generic;

public class TrackManager : MonoBehaviour
{
    public GameObject trackPrefab;
    public float trackLength = 30f;
    public float startSpeed = 12f;
    public float maxSpeed = 30f;
    public float speedIncreaseRate = 0.05f;
    public int visibleTracks = 5;
    public Transform player;

    private List<GameObject> activeTracks = new List<GameObject>();
    private float currentSpeed;
    private float spawnZ = 0f;
    private Rigidbody playerRb;

    void Start()
    {
        currentSpeed = startSpeed;
        spawnZ = player != null ? player.position.z - 10f : 0f;

        if (player != null)
            playerRb = player.GetComponent<Rigidbody>();

        for (int i = 0; i < visibleTracks; i++)
        {
            SpawnTrack();
        }
    }

    void Update()
    {
        if (player == null) return;

        // Oyuncu öldüyse dur
        if (!player.GetComponent<PlayerController>().isAlive) return;

        currentSpeed = Mathf.Min(currentSpeed + speedIncreaseRate * Time.deltaTime, maxSpeed);

        // Arkada kalan parçaları temizle
        for (int i = activeTracks.Count - 1; i >= 0; i--)
        {
            if (activeTracks[i].transform.position.z < player.position.z - trackLength)
            {
                Destroy(activeTracks[i]);
                activeTracks.RemoveAt(i);
            }
        }

        // Önde yeni parça üret
        while (spawnZ < player.position.z + trackLength * visibleTracks)
        {
            SpawnTrack();
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;
        if (!player.GetComponent<PlayerController>().isAlive) return;

        // Rigidbody ile hareket ettir — fizik engine çarpışmaları algılar
        if (playerRb != null)
            playerRb.MovePosition(player.position + Vector3.forward * currentSpeed * Time.deltaTime);
    }

    void SpawnTrack()
    {
        Vector3 spawnPosition = new Vector3(0, 0, spawnZ);
        GameObject newTrack = Instantiate(trackPrefab, spawnPosition, Quaternion.identity);
        activeTracks.Add(newTrack);
        spawnZ += trackLength;
    }

    public float GetSpeed()
    {
        return currentSpeed;
    }
}