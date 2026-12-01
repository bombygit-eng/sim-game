using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 3f;
    public Transform holdPoint;
    public Transform playerCamera;

    private GameObject heldObject;
    private Rigidbody heldObjectRb;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
            {
                TryPickup();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryPickup()
    {
        RaycastHit hit;
        // Trage o raza invizibila din mijlocul camerei
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                heldObject = hit.collider.gameObject;
                heldObjectRb = heldObject.GetComponent<Rigidbody>();

                if (heldObjectRb != null)
                {
                    heldObjectRb.isKinematic = true; // Opreste gravitatia cat timp il tii in mana
                }

                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;
            }
        }
    }

    void DropObject()
    {
        if (heldObjectRb != null)
        {
            heldObjectRb.isKinematic = false; // Porneste gravitatia la loc
        }

        heldObject.transform.SetParent(null);
        heldObject = null;
        heldObjectRb = null;
    }
}
