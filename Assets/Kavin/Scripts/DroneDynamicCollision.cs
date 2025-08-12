using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneDynamicCollision : MonoBehaviour
{
    public GameObject StepUI;
    public GameObject UIHit;
    public bool respawncollided = false;
    public bool stepstobeshown = true;
    public Vector3 collisionPoint;
    public float spawnOffset = 1.0f;
    public Vector3 SpawnPosition;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "DroneCollider" && !respawncollided)
        {
            collisionPoint = collision.contacts[0].point;
            Vector3 offset = (collisionPoint - transform.position).normalized * spawnOffset;
            SpawnPosition = collisionPoint - offset;
            if (!stepstobeshown)
            {
                respawncollided = true;
                UIHit.SetActive(true);
                GetComponent<Rigidbody>().useGravity = true;
                StartCoroutine(Respawndrone(2.0f));
            }

            else if (stepstobeshown && StepUI.activeInHierarchy)
            {
                respawncollided = true;
                StepUI.SetActive(false);
                UIHit.SetActive(true);
                GetComponent<Rigidbody>().useGravity = true;
                StartCoroutine(Respawndrone(2.0f));
            }

        }
    }

    private IEnumerator Respawndrone(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Call the function after the delay
        SpawningDrone();
    }

    public void SpawningDrone()
    {
        GetComponent<Rigidbody>().useGravity = false;
        //GetComponent<Rigidbody>().freezeRotation = true;
        GetComponent<Rigidbody>().velocity = Vector3.zero;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        //transform.position = SpawnPosition.position;
        //transform.rotation = SpawnPosition.rotation;
        transform.position = SpawnPosition;
        transform.rotation = Quaternion.identity;
        UIHit.SetActive(false);
        respawncollided = false;
        if (stepstobeshown)
        {
            StepUI.SetActive(true);
        }
    }
}
