using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] public float bulletSpeed;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] public float shootCooldown;
    Rigidbody2D playerRB;
    Vector2 moveVector;
    
    
    private void Start()
    {
         playerRB = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {

        moveVector = context.ReadValue<Vector2>();

    }

    public void Shoot(InputAction.CallbackContext context)
    {
        if (context.started && shootCooldown <=0)
        {
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            shootCooldown = 0.5f;
        }
    }

    private void Update()
    {
        
        if(shootCooldown >= 0)
        {

            shootCooldown -= Time.deltaTime;

        }

    }

    private void FixedUpdate()
    {
        
        playerRB.linearVelocityX = moveVector.x * moveSpeed;
        if(transform.position.x > 7)
        {

            transform.position = new Vector3(7, transform.position.y, transform.position.z);

        }
        if (transform.position.x < -7)
        {

            transform.position = new Vector3(-7, transform.position.y, transform.position.z);

        }

    }

    
}
