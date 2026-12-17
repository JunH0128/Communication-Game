using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class MonsterManager : MonoBehaviour
{
    private enum MonsterState
    {
        Stalking,
        Banging,
        HeavyBanging,
        GivingUp,
        BreakingIn
    }

    [SerializeField] private DoorManager doorManager;

    [Header("Audio")]
    [SerializeField] private AudioSource doorHitting;
    [SerializeField] private AudioSource heavyHitting;
    [SerializeField] private AudioSource bgGrowling;
    [SerializeField] private AudioSource monsterEnd;

    [Header("Encounter Timing")]
    [SerializeField] private float stalkingDuration = 30f;
    [SerializeField] private float bangingDuration = 20f;
    [SerializeField] private float minGrowlInterval = 4f;
    [SerializeField] private float maxGrowlInterval = 10f;
    [SerializeField] private float doorHitInterval = 2f;
    [SerializeField] private float heavyHitInterval = 1f;
    [SerializeField] private float restartDelay = 20f;

    [Header("Debug")]
    [SerializeField] private bool enableDebugHotkeys = true;
    [SerializeField] private KeyCode debugGrowlKey = KeyCode.G;
    [SerializeField] private KeyCode debugDoorHitKey = KeyCode.D;
    [SerializeField] private KeyCode debugHeavyHitKey = KeyCode.H;
    [SerializeField] private KeyCode debugMonsterEndKey = KeyCode.E;
    [SerializeField] private KeyCode debugFixKey = KeyCode.F;
    [SerializeField] private KeyCode debugBreakInKey = KeyCode.B;

    [Header("Events")]
    [SerializeField] private UnityEvent onMonsterBreakIn;
    [SerializeField] private UnityEvent onMonsterBanging;
    [SerializeField] private UnityEvent onMonsterHeavyBanging;

    private MonsterState currentState;
    private Coroutine encounterCoroutine;
    private int heavyHitCount;
    public bool IsHeavyBanging => currentState == MonsterState.HeavyBanging;

    public int HeavyHitCount => heavyHitCount;
    private void Start()
    {
        encounterCoroutine = StartCoroutine(RunEncounterLoop());
    }

    private void Update()
    {
        if (!enableDebugHotkeys)
        {
            return;
        }

        if (Input.GetKeyDown(debugGrowlKey))
        {
            Debug.Log("Debug growl triggered.");
            PlaySound(bgGrowling);
        }

        if (Input.GetKeyDown(debugDoorHitKey))
        {
            Debug.Log("Debug door hit triggered.");
            PlaySound(doorHitting);
        }

        if (Input.GetKeyDown(debugHeavyHitKey))
        {
            currentState = MonsterState.HeavyBanging;

            if (encounterCoroutine != null)
            {
                StopCoroutine(encounterCoroutine);
            }

            encounterCoroutine = StartCoroutine(RunHeavyBangingPhase());
        }

        if (Input.GetKeyDown(debugMonsterEndKey))
        {
            Debug.Log("Debug monster end triggered.");
            PlaySound(monsterEnd);
        }

        if (Input.GetKeyDown(debugFixKey))
        {
            FixDoor();
        }

        if (Input.GetKeyDown(debugBreakInKey))
        {
            TriggerBreakIn();
        }
    }

    private IEnumerator RunEncounterLoop()
    {
        while (true)
        {
            currentState = MonsterState.Stalking;

            yield return RunStalkingPhase();

            if (currentState == MonsterState.GivingUp)
            {
                yield return GiveUpAndRestart();
                continue;
            }

            if (currentState == MonsterState.BreakingIn)
            {
                TriggerBreakInEvent();
                yield break;
            }

            currentState = MonsterState.Banging;
            onMonsterBanging?.Invoke();

            yield return RunBangingPhase();

            if (currentState == MonsterState.GivingUp)
            {
                yield return GiveUpAndRestart();
                continue;
            }

            if (currentState == MonsterState.BreakingIn)
            {
                TriggerBreakInEvent();
                yield break;
            }

            currentState = MonsterState.HeavyBanging;
            onMonsterHeavyBanging?.Invoke();

            yield return RunHeavyBangingPhase();

            if (currentState == MonsterState.GivingUp)
            {
                yield return GiveUpAndRestart();
                continue;
            }

            if (currentState == MonsterState.BreakingIn)
            {
                TriggerBreakInEvent();
                yield break;
            }
        }
    }

    private IEnumerator RunStalkingPhase()
    {
        float elapsedTime = 0f;

        while (elapsedTime < stalkingDuration)
        {
            float growlDelay = Random.Range(minGrowlInterval, maxGrowlInterval);

            yield return new WaitForSeconds(growlDelay);

            elapsedTime += growlDelay;

            if (currentState != MonsterState.Stalking)
            {
                yield break;
            }

            if (elapsedTime >= stalkingDuration)
            {
                yield break;
            }

            PlaySound(bgGrowling);
        }
    }

    private IEnumerator RunBangingPhase()
    {
        float elapsedTime = 0f;

        while (elapsedTime < bangingDuration)
        {
            PlaySound(doorHitting);

            yield return new WaitForSeconds(doorHitInterval);

            elapsedTime += doorHitInterval;

            if (currentState != MonsterState.Banging)
            {
                yield break;
            }
        }
    }

    private IEnumerator RunHeavyBangingPhase()
    {
        heavyHitCount = 0;
        PlaySound(bgGrowling);

        while (currentState == MonsterState.HeavyBanging)
        {
            PlaySound(heavyHitting);
            heavyHitCount++;

            if (heavyHitCount >= 4)
            {
                TriggerBreakIn();
                yield break;
            }

            yield return new WaitForSeconds(heavyHitInterval);
        }
    }

    private IEnumerator GiveUpAndRestart()
    {
        currentState = MonsterState.GivingUp;
        StopMonsterSounds();
        PlaySound(monsterEnd);

        yield return new WaitForSeconds(restartDelay);
    }

    public void FixDoor()
    {
        if (!IsEncounterActive())
        {
            return;
        }

        Debug.Log("Monster encounter stopped: the door was fixed.");

        currentState = MonsterState.GivingUp;
        StopMonsterSounds();

        if (encounterCoroutine != null)
        {
            StopCoroutine(encounterCoroutine);
        }

        encounterCoroutine = StartCoroutine(RestartAfterDoorFixed());
    }

    public void TriggerBreakIn()
    {
        doorManager.PlayDoorBreakAnimation();

        Debug.Log("Debug break-in triggered.");

        currentState = MonsterState.BreakingIn;
        StopMonsterSounds();

        if (encounterCoroutine != null)
        {
            StopCoroutine(encounterCoroutine);
            encounterCoroutine = null;
        }

        TriggerBreakInEvent();
    }

    private void TriggerBreakInEvent()
    {
        currentState = MonsterState.BreakingIn;
        onMonsterBreakIn?.Invoke();
    }

    private bool IsEncounterActive()
    {
        return currentState == MonsterState.Stalking
            || currentState == MonsterState.Banging
            || currentState == MonsterState.HeavyBanging;
    }

    private void PlaySound(AudioSource source)
    {
        source.PlayOneShot(source.clip);
    }

    private void StopMonsterSounds()
    {
        StopSound(doorHitting);
        StopSound(heavyHitting);
        StopSound(bgGrowling);
        StopSound(monsterEnd);
    }

    private void StopSound(AudioSource source)
    {
        if (source != null)
        {
            source.Stop();
        }
    }

    private void OnDisable()
    {
        if (encounterCoroutine != null)
        {
            StopCoroutine(encounterCoroutine);
        }

        StopMonsterSounds();
    }

    private IEnumerator RestartAfterDoorFixed()
    {
        PlaySound(monsterEnd);

        yield return new WaitForSeconds(restartDelay);

        encounterCoroutine = StartCoroutine(RunEncounterLoop());
    }
}