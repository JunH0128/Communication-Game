using UnityEngine;

public class ToolInteraction : MonoBehaviour
{
    public GameObject grabIMG;
    public GameObject grabbedIMG;
    public Transform hand;
    public AudioSource grab;

    public GameObject highlight1;
    public GameObject highlight2;
    public Transform placeArea;
    public AudioSource place;

    private GameObject curObject;
    private Rigidbody curBody;

    // Update is called once per frame
    void Update()
    {
        // detect hover only when not holding an object
        RaycastHit hitInfo;
        bool hovering = false;
        bool hoveringPlaceArea = false;

        if (curObject == null)
        {
            if (Physics.Raycast(transform.position, transform.forward, out hitInfo, 5f) && hitInfo.rigidbody != null)
            {
                hovering = true;
            }
        }

        if (curObject != null)
        {
            grabIMG.SetActive(false);
            grabbedIMG.SetActive(true);

            if (Physics.Raycast(transform.position, transform.forward, out hitInfo, 5f))
            {
                if (hitInfo.collider.CompareTag("Place Area"))
                {
                    highlight1.SetActive(true);
                    highlight2.SetActive(true);
                    hoveringPlaceArea = true;
                }
                else
                {
                    highlight1.SetActive(false);
                    highlight2.SetActive(false);
                    hoveringPlaceArea = false;
                }
            }
        }
        else if (hovering)
        {
            grabIMG.SetActive(true);
            grabbedIMG.SetActive(false);
        }
        else
        {
            grabIMG.SetActive(false);
            grabbedIMG.SetActive(false);
        }

        // on mouse click, either pickup or drop an item
        if (Input.GetMouseButtonDown(0))
        {
            if (curObject == null)
            {
                // only pick up if we were hovering a valid rigidbody
                if (hovering)
                {
                    PickupItem();
                }
            }
            else
            {
                if (hoveringPlaceArea)
                {
                    PlaceItem();
                }
                else
                {
                    DropItem();
                }  
            }
        }
    }

    //attempts to pick up an item straight ahead
    public void PickupItem()
    {
        if (curObject != null || hand == null)
        {
            return;
        }

        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hitInfo, 10f))
        {
            return;
        }

        Rigidbody body = hitInfo.rigidbody;

        if (body == null || !body.gameObject.CompareTag("Tool"))
        {
            return;
        }

        curObject = body.gameObject;
        curBody = body;

        curBody.useGravity = false;
        curBody.velocity = Vector3.zero;
        curBody.angularVelocity = Vector3.zero;
        curBody.isKinematic = true;

        curObject.transform.SetParent(hand);
        curObject.transform.localPosition = Vector3.zero;
        curObject.transform.localRotation = Quaternion.identity;

        if (grab != null)
        {
            grab.Play();
        }
    }

    // place on specific area
    public void PlaceItem()
    {
        if (place != null)
        {
            place.Play();
        }

        highlight1.SetActive(false);
        highlight2.SetActive(false);

        curBody.useGravity = true;
        curBody.isKinematic = false;

        curObject.transform.position = placeArea.transform.position + Vector3.up * 0.1f;
        curObject.transform.rotation = placeArea.rotation;
        curObject.transform.SetParent(null);

        curBody = null;
        curObject = null;
    }

    //drops the current item
    public void DropItem()
    {
        curBody.useGravity = true;
        curBody.isKinematic = false;
        curObject.transform.SetParent(null);

        curBody = null;
        curObject = null;
    }
}

