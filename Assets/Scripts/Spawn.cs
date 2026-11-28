using UnityEngine;

public class Spawn : MonoBehaviour 
{
    public GameObject patientPrefab;
    public int numPatients;

    public float spawnInterval = 10f;

    void Start() 
    {
        for (int i = 0; i < numPatients; ++i) 
        { 
        
            Instantiate(patientPrefab, this.transform.position, Quaternion.identity);
        }

        Invoke("SpawnPatient", spawnInterval);
    }

    void SpawnPatient() 
    {
        Instantiate(patientPrefab, this.transform.position, Quaternion.identity);
        Invoke("SpawnPatient", spawnInterval);
    }
}
