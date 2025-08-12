using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class FlockingObject : MonoBehaviour
{
    public enum MovementAlgorithm
    {
        idle,
        pathFollowing,
        swarming,
        flocking,
        wave,
        random,
        linear,
    };

    public enum FishSpecies
    {
        none,
        
        Tuna,
        Nettles,
        Shark,

        Helmet,
        Angler,

        Whale,
        Squid,
        Eel
    };

    public Animator animationController => GetComponent<Animator>();
    
    public MovementAlgorithm movementAlgorithm = MovementAlgorithm.flocking;

    [SerializeField]
    public FishSpecies fish;

    public float speed = 5f;

    [Header("Flocking attributes")]

    public float rotationSpeed = 4.0f;
    public float neighborDistance = 3.0f;
    public float avoidanceDistance = 1.0f;

    [Header("Random attributes")]

    public float changeDirectionInterval = 2f;
    public float maxRotationAngle = 45f;
    private float timer;
    private Vector3 randomDirection;

    [Header("Wave attributes")]

    public float waveFrequency = 2f;
    public float waveMagnitude = 1f;
    private float waveTimer = 0f;

    [Header("Swarm attributes")]

    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;
    public float separationWeight = 1f;
    public Transform target;

    [Header("Path following attributes")]

    public Transform[] waypoints;
    public float arrivalDistance = 0.2f;
    private int currentWaypointIndex = 0;

    [Header("Object following attributes")]

    public GameObject leadFish4;
    public float offsetDistance = 2f;
    Vector3 offset;

    [Header("Linear movemant attributes")]

    public Vector3 movemntDirection;
    public bool LocalSpace = false;

    public bool enableMovement;

    public GameObject[] swarmObjects;

    private void Start()
    {
        //for (int i = 0; i < 4; i++)
        //{
        //    if (name.Contains(((FishSpecies)i).ToString()))
        //    {
        //        fish = (FishSpecies)i;
        //        break;
        //    }
        //}

        if(movementAlgorithm == MovementAlgorithm.linear)
        {
            ChangeMovementAlgorithm();
        }
    }

    //private FishSpecies SetSpecies(string fishName)
    //{
    //    for (int i = 0; i < 4; i++)
    //    {
    //        if (fishName.Contains(((FishSpecies)i).ToString()))
    //        {
    //            return ((FishSpecies)i);
    //        }
    //    }
    //    return FishSpecies.none;
    //}

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            ChangeMovementAlgorithm();
        }
    }

    public void ChangeMovementAlgorithm()
    {
        MovementAlgorithm changeTo = movementAlgorithm;
        enableMovement = false;
        StopAllCoroutines();
        switch (changeTo)
        {
            case MovementAlgorithm.idle:
                StopAllCoroutines();
                break;
            case MovementAlgorithm.pathFollowing:
                StartCoroutine(ApplyPathFollowingMovement());
                break;
            case MovementAlgorithm.swarming:
                StartCoroutine(ApplySwarmMovement());
                break;
            case MovementAlgorithm.flocking:
                StartCoroutine(ApplyFlockMovement());
                break;
            case MovementAlgorithm.wave:
                StartCoroutine(ApplyWaveMovement());
                break;
            case MovementAlgorithm.random:
                StartCoroutine(ApplyRandomize());
                break;
            case MovementAlgorithm.linear:
                StartCoroutine(ApplyLinearMovement());
                break;
        }
    }

    IEnumerator ApplyFlockMovement()
    {
        enableMovement = true;

        Debug.Log("Flocking");
        float elapsedTime = 0f;
        while (enableMovement)
        {
            Flock();
            elapsedTime += Time.deltaTime;
            animationController.SetFloat("Blend", speed / 5f);
            yield return new WaitForEndOfFrame();
            if(elapsedTime > 6f)
            {
                movementAlgorithm = MovementAlgorithm.swarming;
                ChangeMovementAlgorithm();
                break;
            }
        }

        Debug.Log("Ending flocking movement");

        StopCoroutine(ApplyFlockMovement());
    }

    private void Flock()
    {
        //GameObject[] objects = GameObject.FindGameObjectsWithTag("FlockingObject");
        Vector3 averagePosition = Vector3.zero;
        Vector3 averageDirection = transform.forward;
        int numNeighbors = 0;
        int numCollisions = 0;

        foreach (GameObject obj in swarmObjects)
        {
            if (obj != gameObject)
            {
                float distance = Vector3.Distance(transform.position, obj.transform.position);

                if (distance <= neighborDistance)
                {
                    averagePosition += obj.transform.position;
                    averageDirection += obj.transform.forward;
                    numNeighbors++;

                    if (distance <= avoidanceDistance)
                    {
                        numCollisions++;
                    }
                }
            }
        }

        if (numNeighbors > 0)
        {
            averagePosition /= numNeighbors;
            averageDirection /= numNeighbors;

            Vector3 direction = (averagePosition - transform.position).normalized;
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
            transform.Translate(0, 0, speed * Time.deltaTime);

            if (numCollisions > 0)
            {
                AvoidCollisions();
            }
        }
    }

    private void AvoidCollisions()
    {
        Vector3 avoidDirection = Vector3.zero;
        //GameObject[] objects = GameObject.FindGameObjectsWithTag("FlockingObject");

        foreach (GameObject obj in swarmObjects)
        {
            if (obj != gameObject)
            {
                float distance = Vector3.Distance(transform.position, obj.transform.position);

                if (distance <= avoidanceDistance)
                {
                    avoidDirection += (transform.position - obj.transform.position).normalized;
                }
            }
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(avoidDirection), rotationSpeed * Time.deltaTime);
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

    IEnumerator ApplyRandomize()
    {
        enableMovement = true;

        Debug.Log("Random");

        while (enableMovement)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                GenerateRandomDirection();
                timer = changeDirectionInterval;
            }

            Move();
            yield return new WaitForEndOfFrame();
        }

        Debug.Log("Ending random movement");

        StopCoroutine(ApplyRandomize());
    }

    private void Move()
    {
        Vector3 newPosition = transform.position + randomDirection * speed * Time.deltaTime;
        transform.position = newPosition;
    }

    private void GenerateRandomDirection()
    {
        float randomAngle = Random.Range(-maxRotationAngle, maxRotationAngle);
        randomDirection = Quaternion.Euler(0f, randomAngle, 0f) * transform.forward;
    }

    public IEnumerator ApplyWaveMovement()
    {
        enableMovement = true;
        while (enableMovement)
        {
            WaveMovementLogic();
            yield return new WaitForEndOfFrame();
        }
        StopCoroutine(ApplyWaveMovement());
    }

    private void WaveMovementLogic()
    {
        waveTimer += Time.deltaTime;
        Vector3 waveOffset = transform.up * Mathf.Sin(waveTimer * waveFrequency) * waveMagnitude;
        transform.position += waveOffset * speed * Time.deltaTime;
    }

    public IEnumerator ApplySwarmMovement()
    {
        enableMovement = true;

        Debug.Log("Swarming");

        while (enableMovement)
        {
            SwarmMovementLogic();
            yield return new WaitForEndOfFrame();
        }

        Debug.Log("Ending swarm movement");

        StopCoroutine(ApplySwarmMovement());
    }

    private void SwarmMovementLogic()
    {
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;
        Vector3 separation = Vector3.zero;
        int neighborCount = 0;

        // Find all neighboring objects within the defined distance
        Collider[] colliders = Physics.OverlapSphere(transform.position, neighborDistance);
        foreach (Collider collider in colliders)
        {
            if (collider != null && collider.gameObject != gameObject)
            {
                // Alignment: Calculate average direction
                alignment += collider.transform.forward;
                neighborCount++;

                // Cohesion: Calculate average position
                cohesion += collider.transform.position;

                // Separation: Calculate avoidance vector
                Vector3 separationVector = transform.position - collider.transform.position;
                separation += separationVector.normalized / separationVector.magnitude;
            }
        }

        if (neighborCount > 0)
        {
            // Calculate average alignment, cohesion, and separation
            alignment /= neighborCount;
            cohesion /= neighborCount;
            separation /= neighborCount;

            // Calculate the desired direction using the weights
            Vector3 desiredDirection = (alignment * alignmentWeight + cohesion * cohesionWeight + separation * separationWeight).normalized;

            // Rotate towards the desired direction
            Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * speed);

            // Move towards the target
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        else if (target != null)
        {
            // If no neighbors found, move towards the target
            Vector3 targetDirection = (target.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }

    public IEnumerator ApplyPathFollowingMovement()
    {
        enableMovement = true;

        Debug.Log("Path following");

        if(leadFish4 == null)
        {
            while (enableMovement)
            {
                PathFollowingMovementLogic();
                yield return new WaitForEndOfFrame();
            }
        }
        else
        {
            yield return new WaitForSeconds(Random.Range(0.2f, 0.8f));
            StartCoroutine(ApplyFollowingMovement());
        }

        Debug.Log("Ending Path movement");

        StopCoroutine(ApplyPathFollowingMovement());
    }

    private void PathFollowingMovementLogic()
    {
        if (waypoints.Length == 0)
        {
            Debug.LogError("No waypoints assigned for Path-following movement.");
            return;
        }

        Vector3 targetPosition = waypoints[currentWaypointIndex].position;

        // Calculate the direction to the target waypoint
        Vector3 direction = (targetPosition - transform.position).normalized;

        // Rotate towards the target waypoint
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);

        // Move towards the target waypoint
        transform.position += transform.forward * speed * Time.deltaTime;

        // Check if the object has reached the current waypoint
        if (Vector3.Distance(transform.position, targetPosition) < arrivalDistance)
        {
            // Move to the next waypoint
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                PostCompletionPathFollowing();
            }
        }
    }

    private void PostCompletionPathFollowing()
    {
        if(fish == FishSpecies.Tuna)
        {
            movementAlgorithm = MovementAlgorithm.idle;
            ChangeMovementAlgorithm();
            movementAlgorithm = MovementAlgorithm.flocking;
            ChangeMovementAlgorithm();
        }
        else if(fish == FishSpecies.Shark)
        {
            gameObject.SetActive(false);
        }
        else
        {
            // Reset to the first waypoint
            currentWaypointIndex = 0;
        }


    }

    public IEnumerator ApplyFollowingMovement()
    {
        enableMovement = true;

        Debug.Log("Object following");

        offset = leadFish4.transform.position - transform.position;

        while (enableMovement)
        {
            FollowObject();
            yield return new WaitForEndOfFrame();
        }

        Debug.Log("Ending follow movement");

        StopCoroutine(ApplyFollowingMovement());
    }
    
    private void FollowObject()
    {
        transform.position = leadFish4.transform.position + offset;
        transform.rotation = leadFish4.transform.rotation;
    }

    public IEnumerator ApplyLinearMovement()
    {
        enableMovement = true;

        Debug.Log("Linear movement");

        while (enableMovement)
        {
            LinearMovemnt();
            yield return new WaitForFixedUpdate();
        }

        Debug.Log("Ending linear movement");

        StopCoroutine(ApplyLinearMovement());
    }

    private void LinearMovemnt()
    {
        if(!LocalSpace)
        {
            transform.Translate((transform.position + movemntDirection)*speed *.01f);
        }
        else
        {
            transform.Translate(transform.TransformDirection(movemntDirection)*speed * .01f);
        }
    }
}