using System.Collections;
using UnityEngine;

public class TunnelTrapSimple : MonoBehaviour
{
    public GameObject spikePrefab;
    public GameObject rollerPrefab;

    public Transform player;
    public Transform exitDoor;

    public float leftX = -6.8f;
    public float rightX = 6.8f;
    public float midX = 0f;
    public float stopX = -6.2f;
    public float doorLeftX = -7.2f;
    public float laneY = -0.55f;

    public int spikeCount = 4;
    public float spawnDelay = 0.3f;
    public float speed = 5.5f;
    public float rollerSpeed = 7.5f;

    private bool waveDone = false;
    private bool doorMoved = false;

    // Call this from TriggerZone near the door (1st time)
    public void StartWaveTrap()
    {
        if (waveDone) return;
        waveDone = true;
        StartCoroutine(WaveRoutine());
    }

    // Call this from TriggerZone near the door (2nd time)
    public void SwapDoorAndRoll()
    {
        if (!waveDone || doorMoved) return;
        doorMoved = true;

        exitDoor.position = new Vector3(doorLeftX, exitDoor.position.y, exitDoor.position.z);
        StartCoroutine(RollOnce(rightX, stopX, true));
    }

    private IEnumerator WaveRoutine()
    {
        // 1. Door side -> Mid (one by one)
        for (int i = 0; i < spikeCount; i++)
        {
            GameObject s = Instantiate(spikePrefab, new Vector3(rightX, laneY, 0f), Quaternion.identity);
            StartCoroutine(MoveSpike(s, midX, true));
            yield return new WaitForSeconds(spawnDelay);
        }

        yield return new WaitForSeconds(1.2f);

        // 2. Left side -> Mid (one by one)
        for (int i = 0; i < spikeCount; i++)
        {
            GameObject s = Instantiate(spikePrefab, new Vector3(leftX, laneY, 0f), Quaternion.identity);
            StartCoroutine(MoveSpike(s, midX, true));
            yield return new WaitForSeconds(spawnDelay);
        }

        yield return new WaitForSeconds(1.2f);

        // 3. Gol roller: Door -> near left, stop, then destroy
        yield return StartCoroutine(RollOnce(rightX, stopX, true));
    }

    private IEnumerator MoveSpike(GameObject obj, float targetX, bool destroyAtEnd)
    {
        while (obj != null)
        {
            Vector3 p = obj.transform.position;
            p.x = Mathf.MoveTowards(p.x, targetX, speed * Time.deltaTime);
            obj.transform.position = p;

            if (Mathf.Abs(p.x - targetX) < 0.05f)
            {
                if (destroyAtEnd) Destroy(obj);
                yield break;
            }
            yield return null;
        }
    }

    private IEnumerator RollOnce(float startX, float targetX, bool destroyAtEnd)
    {
        GameObject r = Instantiate(rollerPrefab, new Vector3(startX, laneY, 0f), Quaternion.identity);

        while (r != null)
        {
            Vector3 p = r.transform.position;
            p.x = Mathf.MoveTowards(p.x, targetX, rollerSpeed * Time.deltaTime);
            r.transform.position = p;
            r.transform.Rotate(0f, 0f, 500f * Time.deltaTime);

            if (Mathf.Abs(p.x - targetX) < 0.05f)
            {
                yield return new WaitForSeconds(0.15f);
                if (destroyAtEnd && r != null) Destroy(r);
                yield break;
            }
            yield return null;
        }
    }
}