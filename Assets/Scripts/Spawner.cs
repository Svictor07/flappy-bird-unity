using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float SpawnerRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;
    private void OnEnable()
    {
        InvokeRepeating(nameof(Spwan), SpawnerRate, SpawnerRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Spwan));
    }

    private void Spwan()
    {
        GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }
}
