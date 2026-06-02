using System.IO;
using UnityEngine;
using UnityEngine.AI; //Navmesh components

public class Enemy : MonoBehaviour
{

    private StateMachine stateMachine;
    private NavMeshAgent agent;
    public NavMeshAgent Agent { get => agent; }
    public GameObject Player { get => player; }

    public string currentState;
    public Path path;

    private GameObject player;

    public Vector3 lastKnownPos;
    public Vector3 LastKnownPos { get => lastKnownPos; set => lastKnownPos = value; }

    [Header("Sight Values")]
    public float sightDistance = 20f; // poso makria blepei ton pekti
    public float fieldOfView = 85f; // h gonia pou blepei ton pekti
    public float eyeHeight = 0.6f;

    [Header("Weapon Values")]
    public Transform gunBarrel;
    [Range(0.1f, 10f)]
    public float fireRate;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = GetComponent<StateMachine>();
        agent = GetComponent<NavMeshAgent>();

        stateMachine.Initialize();

        player = GameObject.FindGameObjectWithTag("Player");

    }

    // Update is called once per frame
    void Update()
    {
        CanSeePlayer(); // boolian sunartisi pou tha epistrefei true/false

        //currentState = stateMachine.activeState.ToString();
    }

    void OnCollisionEnter(Collision collision)      //////////////////////////recognition for hit from player
    {
        if (collision.gameObject.CompareTag("Munition"))
        {
            Debug.Log("HIT!");
        }
    }


    public bool CanSeePlayer()
    {
        if (player != null) 
        {
            if (Vector3.Distance(transform.position, player.transform.position) < sightDistance) 
            {
                Vector3 targetDirection = player.transform.position - transform.position;

                float angleToPlayer = Vector3.Angle(targetDirection, transform.forward);

                if (angleToPlayer >= -fieldOfView && angleToPlayer <= fieldOfView) 
                {
                    Ray ray = new Ray(transform.position +(Vector3.up * eyeHeight), targetDirection);

                    RaycastHit hitInfo = new RaycastHit();
                    if(Physics.Raycast(ray, out hitInfo, sightDistance))
                    {
                        if(hitInfo.transform.gameObject == player)
                        {
                            Debug.DrawRay(ray.origin, ray.direction * sightDistance);
                            return true;
                        }
                    }

                    
                }
            }
        }

        return false;
    }
}
