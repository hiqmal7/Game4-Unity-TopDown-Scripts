using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f; 
    
    [Header("Evade Settings")]
    public float evadeSpeed = 4f;
    public float detectionRadius = 3f; 

    private Transform player;
    private Vector2 startPosition;
    private bool movingRight = true;
    private Rigidbody2D rb;

    void Start()
{
    rb = GetComponent<Rigidbody2D>();
    startPosition = transform.position;
    
    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
    if (playerObj != null) 
    {
        player = playerObj.transform;
        Debug.Log("Player ditemukan oleh Musuh!"); // Tambahkan ini
    }
    else 
    {
        Debug.LogError("Player TIDAK ditemukan! Periksa Tag pada Player."); // Dan ini
    }
}

    void FixedUpdate()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Jika player dekat, musuh menghindar (kabur)
        if (distanceToPlayer <= detectionRadius)
        {
            Vector2 evadeDirection = (transform.position - player.position).normalized;
            rb.MovePosition(rb.position + evadeDirection * evadeSpeed * Time.fixedDeltaTime);
        }
        else // Jika player jauh, kembali patroli
        {
            Patrol();
        }
    }

    void Patrol()
    {
        Vector2 currentPos = rb.position;
        if (movingRight)
        {
            currentPos.x += patrolSpeed * Time.fixedDeltaTime;
            if (currentPos.x >= startPosition.x + patrolDistance) movingRight = false;
        }
        else
        {
            currentPos.x -= patrolSpeed * Time.fixedDeltaTime;
            if (currentPos.x <= startPosition.x - patrolDistance) movingRight = true;
        }
        rb.MovePosition(currentPos);
    }
}