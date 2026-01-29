using UnityEngine;

public class SimpleShooter : MonoBehaviour
{

    public GameObject bulletPrefab;

    public Transform bulletOuter;
    public float moveSpeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void Shoot()
    {
        Instantiate(bulletPrefab, bulletOuter.position, bulletOuter.rotation).GetComponent<Rigidbody>().AddForce(bulletOuter.forward * moveSpeed, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
