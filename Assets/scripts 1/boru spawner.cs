using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class boruspawner : MonoBehaviour
{
    public BirdyReal birdscripts;
    public GameObject borular;
    public float height;
    public float time;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        StartCoroutine(SpawnObject(time));
    }



    public IEnumerator SpawnObject(float time)
    {
        
        while (!birdscripts.isDead)
        {
            Instantiate(borular, new Vector3(3, Random.Range(-height, height), 0), Quaternion.identity);
            yield return new WaitForSeconds(time);
        }
    }
}
