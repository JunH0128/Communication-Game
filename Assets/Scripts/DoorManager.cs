using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private MonsterManager monsterManager;
    [SerializeField] private DoorVisuals doorVisuals;
    [SerializeField] private jumpscareManager jumpscareManager;
    [SerializeField] private ToolInteraction toolInteraction;

    [Header("Interactable References")]
    [SerializeField] private GameObject screw1;
    [SerializeField] private GameObject screw2;
    [SerializeField] private GameObject screw3;
    [SerializeField] private GameObject screwdriver;
    [SerializeField] private Transform screwdriverTip;
    [SerializeField] private GameObject doorFixed;
    [SerializeField] private Animator doorBreakAnimator;

    [Header("Fixing")]
    [SerializeField] private Vector3 fixingRotation = new Vector3(0f, 90f, 180f);

    private readonly bool[] fixedScrews = new bool[3];

    private GameObject fixingScrew;
    private bool doorIsBreaking;

    [Header("Audio")]
    [SerializeField] private AudioSource screwdriverSound;
    [SerializeField] private AudioSource fixedSound;
    [SerializeField] private AudioSource doorBreakSound;
    private Coroutine encounterCoroutine;
    private void Update()
    {

        if (fixingScrew != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ReturnScrewdriverToHand();
            }

            return;
        }

        if (!monsterManager.IsHeavyBanging)
        {
            return;
        }

        if (toolInteraction.HeldObject != screwdriver)
        {
            return;
        }

        if (!Physics.Raycast(
                toolInteraction.transform.position,
                toolInteraction.transform.forward,
                out RaycastHit hit,
                5f))
        {
            return;
        }

        int screwIndex = GetScrewIndex(hit.collider.transform);

        if (screwIndex >= 0
            && !fixedScrews[screwIndex]
            && Input.GetKeyDown(KeyCode.E))
        {
            BeginFixing(screwIndex);
            FinishFixing();
        }
    }

    private int GetScrewIndex(Transform hitTransform)
    {
        if (IsScrew(hitTransform, screw1))
        {
            return 0;
        }

        if (IsScrew(hitTransform, screw2))
        {
            return 1;
        }

        if (IsScrew(hitTransform, screw3))
        {
            return 2;
        }

        return -1;
    }

    private bool IsScrew(Transform hitTransform, GameObject screw)
    {
        return hitTransform == screw.transform
            || hitTransform.IsChildOf(screw.transform);
    }

    private void BeginFixing(int screwIndex)
    {
        fixingScrew = screwIndex switch
        {
            0 => screw1,
            1 => screw2,
            _ => screw3
        };

        screwdriver.transform.SetParent(fixingScrew.transform);
        screwdriver.transform.localRotation = Quaternion.Euler(fixingRotation);
        PositionScrewdriverTipAtScrew();

        screwdriverSound.Play();
    }

    private void PositionScrewdriverTipAtScrew()
    {
        screwdriver.transform.localPosition =
            -(screwdriver.transform.localRotation * screwdriverTip.localPosition);
    }

    private void FinishFixing()
    {
        int screwIndex = GetScrewIndex(fixingScrew.transform);

        fixingScrew.transform.localRotation =
            Quaternion.Euler(fixingRotation);

        fixedScrews[screwIndex] = true;

        fixedSound.Play();
    }
    private void ReturnScrewdriverToHand()
    {
        screwdriver.transform.SetParent(toolInteraction.hand);
        screwdriver.transform.localPosition = Vector3.zero;
        screwdriver.transform.localRotation = Quaternion.identity;

        screwdriverSound.Play();

        fixingScrew = null;

        if (fixedScrews[0] && fixedScrews[1] && fixedScrews[2])
        {
            fixedScrews[0] = false;
            fixedScrews[1] = false;
            fixedScrews[2] = false;
            doorIsBreaking = false;
            doorBreakAnimator.Rebind();
            doorBreakAnimator.Update(0f);
            doorVisuals.ResetDoor();
            monsterManager.FixDoor();
        }
    }

    public void PlayDoorBreakAnimation()
    {
        doorIsBreaking = true;

        doorVisuals.StopSparks();
        doorBreakAnimator.SetTrigger("isBroken");
        doorBreakSound.Play();
    }
    }

