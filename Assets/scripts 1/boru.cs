using UnityEngine;

public class boru : MonoBehaviour
{
    public float speed;

    private void Start()
    {
        Destroy(gameObject,10);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}

