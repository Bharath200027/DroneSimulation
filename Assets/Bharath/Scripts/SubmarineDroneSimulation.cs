using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BNG
{

    public class SubmarineDroneSimulation : MonoBehaviour
    {
        InputManager input;
        public Rigidbody rb;
        public Transform droneBody;
        public GameObject bandwidth;
        [SerializeField] Vector3 point;
        [SerializeField] Material mat1;
        public GameObject Button1;
        public GameObject Button2;
        public GameObject Button3;

        [SerializeField] private GameObject[] propeller;
        [SerializeField] public GameObject drone;


        public float light;
        public float moveSpeed = 0.05f;
        public float rotateSpeed = 1000f;
        public float tiltSpeed = 1f;
        public float tiltAngle = 90f;
        public float turnSpeed = 3f;
        float horizontalInput, verticalInput, upDownInput, lefRightInput;
        public float pitch, yaw, roll;
        public float tiling = 0.5f;

        public float inputMinSlideVal, inputMaxSlideVal, outputMinPR, outputMaxPR;

        [SerializeField]
        public Vector3 maxBound, minBound;

     
        void Update()
        {

            horizontalInput = 0f;
            verticalInput = 0f;
            lefRightInput = 0f;
            upDownInput = 0f;


            horizontalInput = InputBridge.Instance.RightThumbstickAxis.x;
            //verticalInput = InputBridge.Instance.RightThumbstickAxis.y;
            if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.y) >= 0.5f)
            {
                verticalInput = InputBridge.Instance.LeftThumbstickAxis.y;
            }
            if (Mathf.Abs(InputBridge.Instance.LeftThumbstickAxis.x) >= 0.5f)
            {
                lefRightInput = InputBridge.Instance.LeftThumbstickAxis.x;
            }
            //if (Mathf.Abs(InputBridge.Instance.RightThumbstickAxis.y) >= 0.5f)
            //{
                //upDownInput = InputBridge.Instance.LeftThumbstickAxis.y;
                upDownInput = InputBridge.Instance.RightThumbstickAxis.y;
            //}

            if (InputBridge.Instance.YButtonDown) pitch = 1f;
            if (InputBridge.Instance.XButtonDown) pitch = -1f;
            if (InputBridge.Instance.AButtonDown) roll = -1f;
            if (InputBridge.Instance.BButtonDown) roll = -1f;

            MovementLocalRigidBody();
            //TurnDrone();
            //Lights();
            //StopDrone();
            //PropellorStop();
            TiltDrone();
            SignalIndicator();
        }

        void TiltDrone()
        {
            Quaternion targetRotation = Quaternion.Euler(tiltAngle * verticalInput, 0f, tiltAngle * -horizontalInput);



            droneBody.transform.localRotation = Quaternion.Lerp(droneBody.transform.localRotation, targetRotation, tiltSpeed * Time.deltaTime);
        }



        public void TurnDrone()
        {

            Pitch();
            Roll();
        }

        #region Propellor Function



        #region Stop the Propellor
        public void PropellorStop()
        {
            if (InputBridge.Instance.LeftTriggerDown)
            {

                foreach (GameObject i in propeller)
                {
                    i.gameObject.SetActive(false);
                    Debug.Log("The propellor is not active");
                }
            }
            if (InputBridge.Instance.LeftTriggerUp)
            {
                foreach (GameObject i in propeller)
                {

                    i.gameObject.SetActive(true);
                    Debug.Log("The propellor is active");
                }
            }

            Button2.transform.GetChild(0).GetComponent<MeshRenderer>().materials[0] = mat1;

        }
        #endregion

        IEnumerator Stabilization()
        {
            yield return new WaitForSeconds(2.0f);
        }
        #endregion


        public void StopDrone()
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
            Button1.transform.GetChild(0).GetComponent<MeshRenderer>().materials[0] = mat1;
        }

        public void StartDrone()
        {
            rb.constraints = RigidbodyConstraints.None;
        }

        public void SignalIndicator()
        {
            if (InputBridge.Instance.LeftGripDown)
            {
                bandwidth.gameObject.SetActive(true);

            }
        }


        public void Pitch()
        {
            if (InputBridge.Instance.YButtonDown)
            {
                transform.Rotate(new Vector3(40, 0, 0) * Time.deltaTime * turnSpeed);
            }
            if (InputBridge.Instance.XButtonDown)
            {
                transform.Rotate(new Vector3(-40, 0, 0) * Time.deltaTime * turnSpeed);
            }
        }


        public void Lights()
        {
            if (InputBridge.Instance.RightTriggerDown)
            {

                drone.transform.GetChild(0).GetChild(0).GetChild(0).GetChild(2).GetChild(21).gameObject.GetComponent<Light>().enabled = true;
            }
            if (InputBridge.Instance.RightTriggerUp)
            {
                drone.transform.GetChild(0).GetChild(0).GetChild(0).GetChild(2).GetChild(21).gameObject.GetComponent<Light>().enabled = false;
            }
            Button1.transform.GetChild(0).GetComponent<MeshRenderer>().materials[0] = mat1;
        }




        public void Roll()
        {
            if (InputBridge.Instance.AButtonDown)
            {
                transform.Rotate(new Vector3(0, 0, 40) * Time.deltaTime * turnSpeed);

            }
            if (InputBridge.Instance.BButtonDown)
            {
                transform.Rotate(new Vector3(0, 0, -40) * Time.deltaTime * turnSpeed);
            }

        }
        bool move;
        void Movement1()
        {
            // Calculate the movement vector based on the input axes
            Vector3 localMovement = new Vector3(horizontalInput, upDownInput, verticalInput);

            // Normalize the movement vector to maintain consistent speed regardless of direction
            localMovement = localMovement.normalized * moveSpeed * Time.deltaTime;

            // Transform the local movement to global coordinates
            Vector3 globalMovement = transform.TransformDirection(localMovement);

            // Normalize the global movement vector to maintain consistent speed regardless of direction
            //globalMovement = globalMovement.normalized * moveSpeed * Time.deltaTime;


            if (globalMovement.x <= minBound.x)
            {
                //VirtualInputManager.Instance.MoveLeft = false;

                globalMovement = new Vector3(minBound.x, globalMovement.y, globalMovement.z);
                move = false;

            }
            
           if (globalMovement.x >= maxBound.x)
            {
                //VirtualInputManager.Instance.MoveRight = false;
                globalMovement = new Vector3(maxBound.x, globalMovement.y, globalMovement.z);
                move = false;
            }
          
            if (globalMovement.y <= minBound.y)
            {
                //VirtualInputManager.Instance.MoveBack = false;
                globalMovement = new Vector3(globalMovement.x, minBound.y, globalMovement.z);
                move = false;
            }
            
           if (globalMovement.y >= maxBound.y)
            {
                //VirtualInputManager.Instance.MoveForward = false;
          
                globalMovement = new Vector3(globalMovement.x, maxBound.y, globalMovement.z);
                move = false;
            }
           
            if (globalMovement.z <= minBound.z)
            {
                //VirtualInputManager.Instance.MoveBack = false;
                globalMovement = new Vector3(globalMovement.x, globalMovement.y, minBound.z);
                move = false;
            }
            
           if (globalMovement.z >= maxBound.z)
            {
                //VirtualInputManager.Instance.MoveForward = false;
                globalMovement = new Vector3(globalMovement.x, globalMovement.y, maxBound.z);
                move = false;
            }
           
            
            // Move the object by translating its position
            transform.Translate(globalMovement,Space.World);

            // Calculate the rotation amount based on the input axis and speed
            float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

            // Rotate the object around its up axis
            transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);
        }

        void contraint()
        {

            if (transform.position.x <= minBound.x)
            {
                //VirtualInputManager.Instance.MoveLeft = false;

                transform.transform.position = new Vector3(minBound.x, transform.position.y, transform.position.z);
                move = false;

            }
            else
            {
                move = true;
            }
            if (transform.position.x >= maxBound.x)
            {
                //VirtualInputManager.Instance.MoveRight = false;
                transform.transform.position = new Vector3(maxBound.x, transform.position.y, transform.position.z);
                move = false;
            }
            else
            {
                move = true;
            }

            if (transform.position.z <= minBound.z)
            {
                //VirtualInputManager.Instance.MoveBack = false;
                transform.transform.position = new Vector3(transform.position.x, transform.position.y, minBound.z);
                move = false;
            }
            else
            {
                move = true;
            }

            if (transform.position.z >= maxBound.z)
            {
                //VirtualInputManager.Instance.MoveForward = false;
                transform.transform.position = new Vector3(transform.position.x, transform.position.y, maxBound.z);
                move = false;
            }
            else
            {
                move = true;
            }
        }
        private void LateUpdate()
        {
            
        }
        void MovementWorking()
        {
            // Calculate the movement vector based on the input axes
            Vector3 movement = new Vector3(horizontalInput, upDownInput, verticalInput);

            // Normalize the movement vector to maintain consistent speed regardless of direction
            movement = movement.normalized * moveSpeed * Time.deltaTime;


            // Move the object by translating its position
            transform.Translate(movement);

            // Calculate the rotation amount based on the input axis and speed
            float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

            // Rotate the object around its up axis
            transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);
        }

        void MovementLocalRigidBody()
        {
            // Calculate the movement vector based on local axes
            Vector3 localMovement = new Vector3(horizontalInput, upDownInput, verticalInput);

            // Normalize the local movement vector and adjust for speed and time
            localMovement = localMovement.normalized * moveSpeed * Time.deltaTime;

            // Transform the local movement to global coordinates
            Vector3 globalMovement = transform.TransformDirection(localMovement);

       

            // Calculate the new position in global space
            Vector3 newPosition = rb.position + globalMovement;

            // Use Rigidbody.MovePosition to move the object in global space
            rb.MovePosition(newPosition);

            // Calculate the rotation amount based on the input axis and speed
            float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

            // Rotate the object around its up axis (Y-axis) in local space
            transform.Rotate(Vector3.up, rotationAmount, Space.Self);
        }
        void Movement()
        {
            // Calculate the movement vector based on the input axes
            Vector3 movement = new Vector3(horizontalInput, upDownInput, verticalInput);

            // Normalize the movement vector to maintain consistent speed regardless of direction
            movement = movement.normalized * moveSpeed * Time.deltaTime;

            // Calculate the new position before applying constraints
            Vector3 newPosition = transform.localPosition + movement;

            // Constrain movement in the x-direction
            if (newPosition.x < minBound.x)
            {
                newPosition.x = minBound.x; // Constrain x to the minimum bound
            }
            else if (newPosition.x > maxBound.x)
            {
                newPosition.x = maxBound.x; // Constrain x to the maximum bound
            }

            if (newPosition.y < minBound.y)
            {
                newPosition.y = minBound.y; // Constrain y to the minimum bound
            }
            else if (newPosition.y > maxBound.y)
            {
                newPosition.y = maxBound.y; // Constrain y to the maximum bound
            }
            // Constrain movement in the z-direction
            if (newPosition.z < minBound.z)
            {
                newPosition.z = minBound.z; // Constrain z to the minimum bound
            }
            else if (newPosition.z > maxBound.z)
            {
                newPosition.z = maxBound.z; // Constrain z to the maximum bound
            }

            // Move the object to the new constrained position
            transform.localPosition = newPosition;

            // Calculate the rotation amount based on the input axis and speed
            float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

            // Rotate the object around its up axis
            transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);
        }

        void MovementLocalTranslate()
        {
            // Calculate the movement vector based on the input axes
            Vector3 movement = new Vector3(horizontalInput, upDownInput, verticalInput);

            // Normalize the movement vector to maintain consistent speed regardless of direction
            movement = movement.normalized * moveSpeed * Time.deltaTime;


            // Move the object by translating its position
            rb.MovePosition(movement);

            // Calculate the rotation amount based on the input axis and speed
            float rotationAmount = lefRightInput * rotateSpeed * Time.deltaTime;

            // Rotate the object around its up axis
            transform.Rotate(transform.rotation.x, rotationAmount, transform.rotation.z);

         
        }
        public void MapValue(float sliderValue)
        {
            print("input Value :" + sliderValue);
            // Ensure the input value is clamped within the input range.
            sliderValue = Mathf.Clamp(sliderValue, inputMinSlideVal, inputMaxSlideVal);

            // Calculate the ratio of how far the input value is between the input range.
            float inputRange = inputMaxSlideVal - inputMinSlideVal;
            float outputRange = outputMaxPR - outputMinPR;
            float ratio = (sliderValue - inputMinSlideVal) / inputRange;

            // Map the ratio to the output range and return the result.
            float mappedValue = (ratio * outputRange) + outputMinPR;
            //return mappedValue;
            transform.localEulerAngles=new Vector3(mappedValue, 0, 0);
            print("Rotate Angle :" + mappedValue);
        }
        public Text LabelToUpdate;
        public ProjectileLauncher DemoLauncher;
        public void UpdateSliderText(float sliderValue)
        {
            if (LabelToUpdate != null)
            {
                LabelToUpdate.text = "Power : " + (int)sliderValue + "%";
            }

            // Scale Launcher based on slider value
            if (DemoLauncher)
            {
                DemoLauncher.SetForce(DemoLauncher.GetInitialProjectileForce() * (sliderValue / 100));
            }
        }
    }
}