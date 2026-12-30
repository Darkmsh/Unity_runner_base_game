using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject planPrefab;
    [SerializeField] private float speed;
    [SerializeField] private float swipSpeed;
    [SerializeField] private float jumpValue;
    [SerializeField] private GameObject spawnObject;
    private Rigidbody rb;
    private PlayerInputActions input;
    private int playerState = 0;
    private float planLength = 5;
    private float playerPosition = 0;
    private bool goLeft = false;
    private bool goRight = false;
    private bool jump = false;
    private bool destoryPlan = true;
    private GameObject lastPlan;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = new PlayerInputActions();
        planLength = planPrefab.transform.localScale.z * 5;

        for (int i = 1; i < planLength/2; i++)
        {
            int numsOfSpawns = Random.Range(1, 4);

            switch (numsOfSpawns)
            {
                case 1:
                    Spawner(i * 15, Random.Range(-1,2));
                    break;
                case 2:
                    int location = Random.Range(-1,2);
                    Spawner(i * 15, location);
                    switch (location)
                    {
                        case -1:
                            Spawner(i * 15, Random.Range(0,2));
                            break;
                        case 0:
                            bool rand = Random.Range(0,1) > 0.5;
                            if (rand)
                            {
                                Spawner(i * 15, location + 1);
                            }
                            else
                            {
                                Spawner(i * 15, location - 1);
                            }
                                break;
                        case 1:
                            Spawner(i * 15, Random.Range(-1, 1));
                            break;
                    }
                    break;
                case 3:
                    for (int j=-1; j==1; j++)
                    {
                        print(j*4);
                        Spawner(i * 15, j*4);
                    }
                    break;

            }

            

        }

    }
    void Spawner(float zLocation, float spawnXLocation)
    {
        Instantiate(spawnObject, new Vector3(spawnXLocation * 4, 0.5f, zLocation), Quaternion.identity);
    }

    void Start()
    {
        Instantiate(planPrefab, new Vector3(0, 0, 108), Quaternion.identity);
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Jump.performed += Jump;
        input.Player.GoLeft.performed += GoLeft;
        input.Player.GoRight.performed += GoRight;
    }

    private void OnDisable()
    {
        input.Player.Jump.performed -= Jump;
        goLeft = false;
        goRight = false;
        input.Disable();
    }



    void Update()
    {
        GameObject[] plans = GameObject.FindGameObjectsWithTag("Plan");


        if (destoryPlan && gameObject.transform.position.z >= plans[0].transform.position.z + planLength)
        {

            Instantiate(planPrefab, new Vector3(0, 0, plans[1].transform.position.z + planLength + 1), Quaternion.identity);
            lastPlan = plans[0];
            destoryPlan = false;
            Object.Destroy(plans[0], 3);
        }
        else
        {
            if (lastPlan.IsDestroyed())
            {
                destoryPlan = true;
            }

        }

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, speed);

        if (goLeft)
        {
            rb.position = Vector3.MoveTowards(rb.position, new Vector3(playerPosition, rb.position.y, rb.position.z), swipSpeed * Time.deltaTime);
        }
        if (goRight)
        {
            rb.position = Vector3.MoveTowards(rb.position, new Vector3(playerPosition, rb.position.y, rb.position.z), swipSpeed * Time.deltaTime);
        }
    }


    private void Jump(InputAction.CallbackContext context)
    {
        if (jump)
        {
            rb.AddForce(new Vector3(0, jumpValue, 0), ForceMode.Impulse);
        }
        jump = false;
    }

    private void GoRight(InputAction.CallbackContext context)
    {
        if (playerState < 1)
        {
            goRight = true;
            playerState++;
            playerPosition += 4;
        }

    }

    private void GoLeft(InputAction.CallbackContext context)
    {
        if (playerState > -1)
        {
            goLeft = true;
            playerState--;
            playerPosition -= 4;
        }

    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Plan")
        {
            jump = true;
        }
    }
}