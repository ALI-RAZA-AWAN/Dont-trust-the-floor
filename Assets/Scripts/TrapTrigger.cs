using System.Collections.Generic;
using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    public SimpleSpikeTrap trap;

    [Header("Sequence Objects")]
    public GameObject spikePrefab;
    public GameObject rollerPrefab;
    public Transform exitDoor;

    [Header("Positions")]
    public float leftX = -6.8f;
    public float rightX = 6.8f;
    public float midX = 0f;
    public float stopX = -6.2f;
    public float doorLeftX = -7.2f;
    public float laneY = -0.55f;

    [Header("Wave Settings")]
    public int spikeCount = 4;
    public float spawnDelay = 0.6f;
    public float spikeSpeed = 5.5f;
    public float rollerSpeed = 7.5f;

    private int stage = 0; // 0: wait 1st hit, 1: right->mid, 2: left->mid, 3: roller1, 4: wait 2nd hit, 5: roller2, 6: done
    private int spawnedCount = 0;
    private float spawnTimer = 0f;

    private readonly List<GameObject> activeSpikes = new List<GameObject>();
    private readonly List<float> spikeTargets = new List<float>();

    private GameObject activeRoller;
    private float rollerTargetX;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (trap != null && stage == 0)
            trap.TriggerTrap();

        if (stage == 0)
        {
            ClearSpikes();
            stage = 1;
            spawnedCount = 0;
            spawnTimer = 0f;
        }
        else if (stage == 4)
        {
            ClearSpikes();
            ClearRoller();

            if (exitDoor != null)
                exitDoor.position = new Vector3(doorLeftX, exitDoor.position.y, exitDoor.position.z);

            SpawnRoller(rightX, stopX);
            stage = 5;
        }
    }

    private void Update()
    {
        MoveSpikes();
        MoveRoller();

        if (stage == 1)
            RunWave(rightX, midX, 2);
        else if (stage == 2)
            RunWave(leftX, midX, 3);
        else if (stage == 3 && activeSpikes.Count == 0 && activeRoller == null)
        {
            SpawnRoller(rightX, stopX);
            stage = 4;
        }
        else if (stage == 5 && activeRoller == null)
        {
            stage = 6;
        }
    }

    private void RunWave(float startX, float destX, int nextStage)
    {
        spawnTimer -= Time.deltaTime;

        if (spawnedCount < spikeCount && spawnTimer <= 0f)
        {
            SpawnSpike(startX, destX);
            spawnedCount++;
            spawnTimer = spawnDelay;
        }
        else if (spawnedCount >= spikeCount && activeSpikes.Count == 0)
        {
            spawnedCount = 0;
            spawnTimer = 0f;
            stage = nextStage;
        }
    }

    private void SpawnSpike(float startX, float destX)
    {
        if (spikePrefab == null) return;

        GameObject sp = Instantiate(spikePrefab, new Vector3(startX, laneY, 0f), Quaternion.identity);
        activeSpikes.Add(sp);
        spikeTargets.Add(destX);
    }

    private void MoveSpikes()
    {
        for (int i = activeSpikes.Count - 1; i >= 0; i--)
        {
            GameObject sp = activeSpikes[i];
            if (sp == null)
            {
                activeSpikes.RemoveAt(i);
                spikeTargets.RemoveAt(i);
                continue;
            }

            float destX = spikeTargets[i];
            Vector3 pos = sp.transform.position;
            pos.x = Mathf.MoveTowards(pos.x, destX, spikeSpeed * Time.deltaTime);
            sp.transform.position = pos;

            if (Mathf.Abs(pos.x - destX) < 0.08f)
            {
                Destroy(sp);
                activeSpikes.RemoveAt(i);
                spikeTargets.RemoveAt(i);
            }
        }
    }

    private void SpawnRoller(float startX, float destX)
    {
        if (rollerPrefab == null) return;

        activeRoller = Instantiate(rollerPrefab, new Vector3(startX, laneY, 0f), Quaternion.identity);
        rollerTargetX = destX;
    }

    private void MoveRoller()
    {
        if (activeRoller == null) return;

        Vector3 pos = activeRoller.transform.position;
        pos.x = Mathf.MoveTowards(pos.x, rollerTargetX, rollerSpeed * Time.deltaTime);
        activeRoller.transform.position = pos;
        activeRoller.transform.Rotate(0f, 0f, 500f * Time.deltaTime);

        if (Mathf.Abs(pos.x - rollerTargetX) < 0.08f)
        {
            ClearRoller();
        }
    }

    private void ClearSpikes()
    {
        for (int i = 0; i < activeSpikes.Count; i++)
        {
            if (activeSpikes[i] != null)
                Destroy(activeSpikes[i]);
        }
        activeSpikes.Clear();
        spikeTargets.Clear();
    }

    private void ClearRoller()
    {
        if (activeRoller != null)
            Destroy(activeRoller);
        activeRoller = null;
    }
}