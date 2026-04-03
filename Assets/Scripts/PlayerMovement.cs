using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb; 
    private int count;
    private float movementX;
    private float movementY;
    private float invincibleTimer = 1.5f;
    public float speed = 0;
    public TextMeshProUGUI countText;

    [HideInInspector] public bool isInvisible = false;
    private bool isGameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
    }
 
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x; 
        movementY = movementVector.y; 
    }

    void FixedUpdate() 
{
    if (isGameOver) return;
    if (invincibleTimer > 0) invincibleTimer -= Time.fixedDeltaTime;

    Vector3 movement = new Vector3(movementX, 0.0f, movementY);
    rb.AddForce(movement * speed); 
}   

    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("collectibles")) 
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    void SetCountText() 
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 12)
        {
            isGameOver = true;
            Destroy(GameObject.FindGameObjectWithTag("enemy"));
            FindObjectOfType<UIManager>().ShowGameOver(true);
        }
    }

    private void OnCollisionEnter(Collision collision)
{
    if (isGameOver || isInvisible || invincibleTimer > 0) return;

    if (collision.gameObject.CompareTag("enemy"))
    {
        isGameOver = true;
        FindObjectOfType<UIManager>().ShowGameOver(false);
        Destroy(gameObject); 
    }
}
}
