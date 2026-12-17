using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jumpscareManager : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource doorBreaking;
    [SerializeField] private AudioSource screaming;
    [SerializeField] private AudioSource monster;
    [SerializeField] private DoorManager doorManager;

    [Header("Screen")]
    [SerializeField] private GameObject jumpscareScreen;

    public void BreakIn()
    {
        doorManager.PlayDoorBreakAnimation();
        doorBreaking.Play();
        screaming.Play();
        monster.Play();
        jumpscareScreen.SetActive(true);
    }
}
