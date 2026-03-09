using System.Collections;
using UnityEngine;

public class AISpawner : MonoBehaviour
{
    [SerializeField] GameObject Object;

    void Start()
    {
        StartCoroutine(SpawnCR());
    }

    void Update()
    {
        
    }

    public IEnumerator SpawnCR()
    {
        yield return new WaitForSeconds(3.0f);

        GameObject.Instantiate(Object);

        
    }

}
