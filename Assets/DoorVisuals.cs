
using UnityEngine;

// Door models + sparks (was DoorManager on ronthings; renamed so it doesn't clash with the door-fixing DoorManager)
public class DoorVisuals : MonoBehaviour
{
    [Header("Door Models")]
    [SerializeField] private GameObject normalDoor;
    [SerializeField] private GameObject damagedDoor;
    [SerializeField] private GameObject brokenDoor;

    [Header("Particles")]
    [SerializeField] private ParticleSystem electricSparks;
    [SerializeField] private ParticleSystem electricSparks2;

    private void Start()
    {
        ResetDoor();
    }

    public void StartBanging()
    {
        normalDoor.SetActive(false);
        damagedDoor.SetActive(true);
        brokenDoor.SetActive(true);

        electricSparks.gameObject.SetActive(true);
        electricSparks2.gameObject.SetActive(true);
    }

    public void StartHeavyBanging()
    {
        damagedDoor.SetActive(false);
        brokenDoor.SetActive(true);
        
        electricSparks.gameObject.SetActive(true);
        electricSparks2.gameObject.SetActive(true);
    }

    public void ResetDoor()
    {
        normalDoor.SetActive(true);
        damagedDoor.SetActive(false);
        brokenDoor.SetActive(false);

        electricSparks.gameObject.SetActive(false);
        electricSparks2.gameObject.SetActive(false);
    }
}
