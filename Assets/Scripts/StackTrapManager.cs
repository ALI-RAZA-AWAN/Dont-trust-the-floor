using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackTrapManager : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform middleFloor;
    public float leftSpawnX = -5f;
    public float rightSpawnX = 5f;
    public float stepHeight = 1f;
    public int totalSteps = 5;
    public float interval = 1.5f;
    public float slideSpeed = 12f;
    public float dropDelay = 2f;
    public float dropSpeed = 10f;

    private List<GameObject> spawnedBlocks = new List<GameObject>();
    private bool started;

    public void StartTrap()
    {
        if (started) return;
        started = true;
        spawnedBlocks.Add(middleFloor.gameObject);
        StartCoroutine(RunSequence());
    }

    private IEnumerator RunSequence()
    {
        float baseY = middleFloor.position.y;
        float targetX = middleFloor.position.x;

        for (int i = 1; i <= totalSteps; i++)
        {
            yield return new WaitForSeconds(interval);

            bool fromRight = (i % 2 == 1);
            float startX = fromRight ? rightSpawnX : leftSpawnX;
            float y = baseY + (i * stepHeight);

            Vector3 spawnPos = new Vector3(startX, y, 0f);
            Vector3 targetPos = new Vector3(targetX, y, 0f);

            GameObject block = Instantiate(blockPrefab, spawnPos, Quaternion.identity);
            spawnedBlocks.Add(block);

            while (Vector3.Distance(block.transform.position, targetPos) > 0.02f)
            {
                block.transform.position = Vector3.MoveTowards(block.transform.position, targetPos, slideSpeed * Time.deltaTime);
                yield return null;
            }
            block.transform.position = targetPos;
        }

        yield return new WaitForSeconds(dropDelay);

        float elapsed = 0f;
        while (elapsed < 3f)
        {
            elapsed += Time.deltaTime;
            foreach (GameObject b in spawnedBlocks)
            {
                if (b != null)
                    b.transform.position += Vector3.down * dropSpeed * Time.deltaTime;
            }
            yield return null;
        }
    }
}