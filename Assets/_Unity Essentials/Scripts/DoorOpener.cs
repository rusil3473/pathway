using UnityEngine;

public class DoorOpener : MonoBehaviour
{

    private Animator doorAnim;
    private Collider doorCollider;
    private bool isOpen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnim = GetComponent<Animator>();
        doorCollider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorAnim != null )
            {
               
                    doorAnim.SetBool("isOpen", !isOpen);
                    isOpen = !isOpen;
               
            }
        }
    }

}

