using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 4f;
    public Transform holdPoint;
    public Transform playerCamera;

    private GameObject heldObject;
    private Rigidbody heldObjectRb;
    private Collider heldObjectCol;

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
                TryPlaceOrDrop();
            }
        }
    }

    void TryPickup()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactRange))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                heldObject = hit.collider.gameObject;
                heldObjectRb = heldObject.GetComponent<Rigidbody>();
                heldObjectCol = heldObject.GetComponent<Collider>();

                if (heldObjectRb != null) heldObjectRb.isKinematic = true;
                if (heldObjectCol != null) heldObjectCol.enabled = false;

                heldObject.transform.SetParent(holdPoint);
                heldObject.transform.localPosition = Vector3.zero;
                heldObject.transform.localRotation = Quaternion.identity;
            }
        }
    }

    void TryPlaceOrDrop()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, interactRange))
        {
            if (hit.collider.CompareTag("ShelfSpot"))
            {
                // O scoatem din mana si o punem fix deasupra placutei, fara sa ii stricam marimea
                heldObject.transform.SetParent(null);
                heldObject.transform.position = hit.collider.transform.position + new Vector3(0f, 0.2f, 0f);
                heldObject.transform.rotation = hit.collider.transform.rotation;

                if (heldObjectCol != null) heldObjectCol.enabled = true;
                // Ramane kinematic ca sa stea fix pe raft pana o iei iar

                heldObject = null;
                heldObjectRb = null;
                heldObjectCol = null;
                return;
            }
        }

        if (heldObjectCol != null) heldObjectCol.enabled = true;
        if (heldObjectRb != null) heldObjectRb.isKinematic = false;

        heldObject.transform.SetParent(null);
        heldObject = null;
        heldObjectRb = null;
        heldObjectCol = null;
    }
}
