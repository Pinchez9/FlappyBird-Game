using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipes;
    private float variance;
    public float timeBetweenSpawn;
    public float elapsedTime;

    void Start()
    {
        elapsedTime = 0.0f;
    }

    public void spawnPipes()
    {
        variance = Random.Range(-1.0f, 1.0f);
        Vector3 pos = new Vector3(this.transform.position.x, this.transform.position.y + variance, 1.0f);
        Quaternion q = this.transform.rotation;
        Instantiate(pipes, pos, q);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime > timeBetweenSpawn)
        {
            spawnPipes();
            elapsedTime = 0.0f;
        }
    }
}