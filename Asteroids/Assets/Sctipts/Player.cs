using System.Runtime.CompilerServices;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    [Header("Ship Perameters")]
    [SerializeField] private float shipAcceleration = 10f;
    [SerializeField] private float shipMaxVelocity = 10f;
    [SerializeField] private float shipRotationSpeed = 200f;
    [SerializeField] private float bulletSpeed = 8f;


    [Header("Objects")]

    [SerializeField] private Transform bulletSpawn;
    [SerializeField] private GameObject bullet;

    [SerializeField] private Rigidbody2D bulletPrefab;



    private Rigidbody2D shipRigidbody;
    private bool isAlive = true;
    private bool isAccelerating = false;
    private bool isback = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        shipRigidbody = GetComponent<Rigidbody2D>();
        bulletPrefab = bullet.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (isAlive)
        {
            HandleShipAcceleration();
            HandleShipRotation();
            HandleShooting();

        }

    }
    private void FixedUpdate()
    {
        if (isAlive && isAccelerating)
        //Increase Velocity
        {
            shipRigidbody.AddForce(shipAcceleration * transform.up);
            shipRigidbody.linearVelocity = Vector2.ClampMagnitude(shipRigidbody.linearVelocity, shipMaxVelocity);
        }
        if (isAlive && isback)
        //Decrease Velocity
        {
            shipRigidbody.AddForce(-shipAcceleration * transform.up);
            shipRigidbody.linearVelocity = Vector2.ClampMagnitude(shipRigidbody.linearVelocity, shipMaxVelocity);
        }

    }
    private void HandleShipAcceleration()
    {
        //Acceleration
        isAccelerating = Input.GetKey(KeyCode.UpArrow);
        isback = Input.GetKey(KeyCode.DownArrow);
    }

    private void HandleShipRotation()
    {
        //Rotation
        if (Input.GetKey(KeyCode.LeftArrow))
        { transform.Rotate(shipRotationSpeed * Time.deltaTime * transform.forward); }

        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(-shipRotationSpeed * Time.deltaTime * transform.forward);
        }
    }

    private void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Rigidbody2D bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
            bullet.AddForce(bulletSpeed * transform.up, ForceMode2D.Impulse);
        }
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("astroid"))
        {
            bool isAlive = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Destroy(gameObject);

        }
    }

    }
    
    