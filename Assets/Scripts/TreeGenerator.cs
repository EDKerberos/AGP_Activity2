using UnityEngine;

public class TreeGenerator : MonoBehaviour
{
    [SerializeField] private Vector3 randomPos;
    [SerializeField] private int treeCount;
    private int treeLimit = 15;
    private float areaSize = 25f;

    [Header("Raycast Settings")]
    private RaycastHit hit;
    private float maxDistance = 100f;

    [Header("Instantiate Settings")]
    [SerializeField] private GameObject treePrefab;

    void Update()
    {
        if (treeCount < treeLimit)
        {
            CheckTerrain();
        }
    }

    private void CheckTerrain()
    {
        float randomX = Random.Range(areaSize / 2f, areaSize / 2f);
        float randomZ = Random.Range(areaSize / 2f, areaSize / 2f);
        randomPos = new Vector3(randomX, 5, randomZ);

        if (Physics.Raycast(randomPos, Vector3.down, out hit, maxDistance))
        {
            if (hit.collider.CompareTag("Water"))
            {
                Debug.Log("U hit water, no tree");
                //CheckTerrain();
            }
            else if (hit.collider.CompareTag("Island"))
            {
                CheckForNeighbors();
                //Debug.Log("lets make a beautiful tree....");
            }
        }
    }

    private void CheckForNeighbors()
    {
        Collider[] treeHits = Physics.OverlapSphere(hit.transform.position, 5f);

        foreach(Collider treeHit in treeHits)
        {
            if (treeHit.CompareTag("Tree"))
            {
                Debug.Log("There's a tree closeby, re-attempting placement.");

                if (treeCount < treeLimit)
                {
                    CheckTerrain();
                }
            }
            else
            {
                GrowTree();
            }
        }
    }

    private void GrowTree()
    {
        Instantiate(treePrefab, Vector3.zero, Quaternion.identity);
        treeCount++;
    }
}
