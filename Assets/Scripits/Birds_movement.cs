using System;
using UnityEngine;


public class Birds_movement : MonoBehaviour
{
    private Rigidbody2D body;
    public GameObject heartEffectPrefab; // Drag your HeartBurst prefab here

    public int playerrid;//set 1 for red bird and set 2 for blue bird 

    public float horizentalspeed = 10f;//right and left movement speed
    public float flyingspeed = 8f;//for flying upward 


    public Transform Wallcheckpoint;
    public bool istouchingwall;//if birds hit the obstacle
    public float checkradius = 0.3f;
    public LayerMask WallsLayer;//if bird hit the walls, the game end
    public LayerMask RingsLayer;//if player go inside the correct ring....he will get score

    //for gaming music effect
    public AudioClip PointCollectEffect;
    [Range(0, 1)] public float pointVolume = 0.5f; //  variable to control PointCollecting effect
    private AudioSource audisource;



    [Range(0, 1)] public float lerpAmount = 0.1f; // How "smooth" the movement is
    public float tiltAngle = 45f; // The angle the bird tilts
    public float tiltSpeed = 10f; // How fast it rotates
    private float moveplayer = 0f;

    void Start()
    {
        // Get the AudioSource from AudioManager or the bird itself
        audisource = GameObject.Find("AudioManager").GetComponent<AudioSource>();
    }

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        body.freezeRotation = false;//as birds will rotate when take turn left/right
        body.gravityScale = 0;
    }

    void Update()
    {
        //input players
        moveplayer = 0f;

        if (playerrid == 1)
        {
            if (Input.GetKey(KeyCode.A)) moveplayer = -1f;
            if (Input.GetKey(KeyCode.D)) moveplayer = 1f;
        }
        else if (playerrid == 2)
        {
            if (Input.GetKey(KeyCode.RightArrow)) moveplayer = 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) moveplayer = -1f;
        }
        // 2. TILT LOGIC (The "Real Feel")
        HandleRotation();


    }
    void FixedUpdate()
    {
        // 3. for smooth movement 
        // This makes the bird speed up and slow down smoothly instead of snapping
        float targetXVelocity = moveplayer * horizentalspeed;
        float smoothX = Mathf.Lerp(body.linearVelocity.x, targetXVelocity, lerpAmount);

        body.linearVelocity = new Vector2(smoothX, flyingspeed);
    }
    void HandleRotation()
    {
        // Target rotation based on movement
        // If moving right (1), angle is -45. If moving left (-1), angle is 45.
        float targetAngle = -moveplayer * tiltAngle;

        // Smoothly rotate towards that angle
        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * tiltSpeed);
    }

    //when birds collect hearts...he will obtain points
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Rings"))
        {
            audisource.PlayOneShot(PointCollectEffect,pointVolume);

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(playerrid);
                // heart effects 
                if (heartEffectPrefab != null)
                {
                    Instantiate(heartEffectPrefab, other.transform.position, Quaternion.identity);
                }
                //if want to  Make the ring vanish so we don't score twice!
                Destroy(other.gameObject);
                Debug.Log("Point gained by Player " + playerrid);
            }

        }
        if (other.gameObject.CompareTag("Walls"))
        {
            GameResultManager.instance.GameOverWallhit();
        }

        if (other.gameObject.CompareTag("Deadline"))
        {
            if (GameResultManager.instance != null)
            {
                GameResultManager.instance.GameOverHittingDeadline();
            }
        }

    }
}
