using UnityEngine;


public class SpawnManager : MonoBehaviour
{
[SerializeField] private GameObject obstaclePrefab;
[SerializeField] private GameObject orbPrefab;
[SerializeField] private bool CanSpawnObjects;
private Vector3 spawnPosSpikes = new Vector3(40f, 2.5f, 0f);
private Vector3 spawnPosOrbs = new Vector3(39.5f, 6f, 0f);
private float startDelay = 2;
private float repeatRate = 2;



// Start is called once before the first execution of Update after the MonoBehaviour is created
void Start()
{
InvokeRepeating("SpawnObjects", startDelay, repeatRate);
}
void SpawnObjects()
{
if (!CanSpawnObjects || GameManager.Instance.gameOver)
{
return;
}
//count++;
//Debug.Log($"Count {count}");
if (!GameManager.Instance.gameOver)
Instantiate(obstaclePrefab, spawnPosSpikes, obstaclePrefab.transform.rotation);
Instantiate(orbPrefab, spawnPosOrbs, orbPrefab.transform.rotation);
if (GameManager.Instance.gameOver)
{
//Debug.Log("was told to stop b/c game over");
CancelInvoke();
}
}
}