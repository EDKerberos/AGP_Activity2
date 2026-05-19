using UnityEngine;
using System.Collections;

public class TreeGenerator : MonoBehaviour
{
    [Header("Raycast Settings")]
    private RaycastHit hit;
    private float maxDistance = 100f;
    private float areaSize = 15f;
    [SerializeField] private Vector3 randomPos;

    [Header("Instantiate Settings")]
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private int treeCount;
    [SerializeField] private int treeLimit;
    [SerializeField] private float treeSpacing;

    void Start()
    {
        StartCoroutine(GenerateTrees());
    }

    private IEnumerator GenerateTrees()
    {
        while (treeCount < treeLimit)
        {
            CheckTerrain();

            yield return null;
        }
    }

    private void CheckTerrain()
    {
        float randomX = Random.Range(-areaSize, areaSize);
        float randomZ = Random.Range(-areaSize, areaSize);

        randomPos = new Vector3(randomX, 50f, randomZ);

        if (Physics.Raycast(randomPos, Vector3.down, out hit, maxDistance))
        {
            if (hit.collider.CompareTag("Water"))
            {
                return;
            }

            if (hit.collider.CompareTag("Island"))
            {
                bool hasNeighbor = CheckForNeighbors(hit.point);

                if (!hasNeighbor)
                {
                    GrowTree(hit.point);
                }
            }
            else
            {
                return;
            }
        }
    }

    private bool CheckForNeighbors(Vector3 pos)
    {
        Collider[] treeHits = Physics.OverlapSphere(pos, treeSpacing);

        foreach(Collider treeHit in treeHits)
        {
            if (treeHit.CompareTag("Tree"))
            {
                return true;
            }
        }

        return false;
    }

    private void GrowTree(Vector3 spawnPos)
    {
        Instantiate(treePrefab, spawnPos, Quaternion.identity);
        treeCount++;
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawLine(randomPos, randomPos + Vector3.down * 100f);

        if (hit.collider != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(hit.point, 0.5f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(hit.point, treeSpacing);
        }
    }*/
}
