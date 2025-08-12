using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BNG;

public class SnaptoSocket : GrabbableEvents
{
    public GameObject SnapPosition;
    public Grabbable grabpt;
    Grabber grabberHolding;

    public GameObject Dummy_Male_socket;
    public GameObject Original_Male_Socket;

    public GameObject objectWithAnimation;
    public override void OnGrab(Grabber grabber)
    {
        grabberHolding = grabber;
    }
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "FPV_Socket_Battery")
        {
            
            print("FPV_Socket_Battery");
            grabpt.DropItem(grabberHolding);
            this.transform.position = SnapPosition.transform.position;
            this.transform.rotation = SnapPosition.transform.rotation;
            Activate_Animation();
            RemoveComponent();
            Activate_Male_Socket();

        }
    }

    public void Activate_Male_Socket()
    {
        print("Activate_Male_Socket");
        Dummy_Male_socket.SetActive(false);
        Original_Male_Socket.SetActive(true);
    }

    public void RemoveComponent()
    {
        print("Remove Component");
        gameObject.GetComponent<Grabbable>().enabled= false;
        Destroy(gameObject.GetComponent<Rigidbody>());
    }

    public void Activate_Animation()
    {
        print("Activate Animation");
        objectWithAnimation.GetComponent<Animator>().Play("Strap_Anim");
    }
}
