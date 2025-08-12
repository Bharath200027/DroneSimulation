using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{

    public Transform lockBody;
    public float tiltAngle = 45f;
    public float tiltSpeed = 3f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Rotate();
    }

    public void Rotate()
    {
        float tiltAroundX = Input.GetAxis("Vertical") * tiltAngle;
        // Rotate the cube by converting the angles into a quaternion.
        Quaternion target = Quaternion.Euler(tiltAroundX, 0, 0);

        // Dampen towards the target rotation
        transform.rotation = Quaternion.Slerp(lockBody.transform.localRotation, target, Time.deltaTime * tiltSpeed);
    }
}
