using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(MonsterAI))]
public class MonsterAudio : MonoBehaviour
{
    [Header("Footsteps")]
    public AudioClip[] footstepClips;
    public float walkStepDistance = 1.1f;
    public float runStepDistance = 1.8f;
    public float runSpeedThreshold = 3.5f;  // between your walk (2) and run (5) speeds
    [Range(0f, 1f)] public float footstepVolume = 0.8f;
    public Vector2 footstepPitchRange = new Vector2(0.9f, 1.1f);
    public float minMoveSpeed = 0.3f;

    [Header("Screeches")]
    public AudioClip[] screechClips;         // random and chase-start screeches
    public AudioClip[] chaseEndClips;        // chase-end screeches (falls back to screechClips if empty)
    public bool screechWhenChaseStarts = true;
    public bool screechWhenChaseEnds = true;
    public Vector2 idleScreechInterval = new Vector2(15f, 40f);
    public Vector2 chaseScreechInterval = new Vector2(5f, 12f);
    public float screechCooldown = 3f;       // minimum gap between any two screeches
    [Range(0f, 1f)] public float screechVolume = 1f;
    public Vector2 screechPitchRange = new Vector2(0.85f, 1.1f);

    [Header("3D Sound")]
    public float footstepMaxDistance = 25f;
    public float screechMaxDistance = 60f;

    NavMeshAgent agent;
    MonsterAI ai;
    AudioSource stepSource;
    AudioSource screechSource;

    float distanceAccum;
    float nextScreechTime;
    float lastScreechTime = -999f;
    int lastStepIndex = -1;
    int lastScreechIndex = -1;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<MonsterAI>();
        stepSource = CreateSource(footstepMaxDistance);
        screechSource = CreateSource(screechMaxDistance);
        ScheduleNextScreech();
    }

    void OnEnable() { ai.StateChanged += OnStateChanged; }
    void OnDisable() { ai.StateChanged -= OnStateChanged; }

    AudioSource CreateSource(float maxDistance)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.playOnAwake = false;
        s.spatialBlend = 1f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.minDistance = 2f;
        s.maxDistance = maxDistance;
        return s;
    }

    void Update()
    {
        HandleFootsteps();

        if (Time.time >= nextScreechTime)
        {
            PlayScreech(screechClips, false);
            ScheduleNextScreech();
        }
    }

    // ---------- Screeches ----------

    void OnStateChanged(MonsterAI.State from, MonsterAI.State to)
    {
        if (to == MonsterAI.State.Chase && from != MonsterAI.State.Chase && screechWhenChaseStarts)
        {
            PlayScreech(screechClips, true);
        }
        else if (from == MonsterAI.State.Chase && to != MonsterAI.State.Chase && screechWhenChaseEnds)
        {
            AudioClip[] clips = (chaseEndClips != null && chaseEndClips.Length > 0) ? chaseEndClips : screechClips;
            PlayScreech(clips, true);
        }
    }

    void PlayScreech(AudioClip[] clips, bool isEvent)
    {
        if (clips == null || clips.Length == 0) return;
        if (Time.time - lastScreechTime < screechCooldown) return;
        if (!isEvent && screechSource.isPlaying) return;   // random screeches never overlap

        lastScreechTime = Time.time;
        ScheduleNextScreech();

        int i = PickIndex(clips.Length, lastScreechIndex);
        lastScreechIndex = i;

        screechSource.pitch = Random.Range(screechPitchRange.x, screechPitchRange.y);
        screechSource.PlayOneShot(clips[i], screechVolume);
    }

    void ScheduleNextScreech()
    {
        Vector2 range = ai.CurrentState == MonsterAI.State.Chase ? chaseScreechInterval : idleScreechInterval;
        nextScreechTime = Time.time + Random.Range(range.x, range.y);
    }

    // ---------- Footsteps ----------

    void HandleFootsteps()
    {
        if (footstepClips == null || footstepClips.Length == 0) return;

        float speed = agent.velocity.magnitude;
        if (speed < minMoveSpeed)
        {
            distanceAccum = 0f;
            return;
        }

        bool running = speed >= runSpeedThreshold;
        distanceAccum += speed * Time.deltaTime;
        float stride = running ? runStepDistance : walkStepDistance;

        if (distanceAccum >= stride)
        {
            distanceAccum -= stride;

            int i = PickIndex(footstepClips.Length, lastStepIndex);
            lastStepIndex = i;

            stepSource.pitch = Random.Range(footstepPitchRange.x, footstepPitchRange.y);
            stepSource.PlayOneShot(footstepClips[i], footstepVolume * (running ? 1f : 0.7f));
        }
    }

    // Random clip that avoids repeating the previous one
    int PickIndex(int count, int last)
    {
        if (count == 1) return 0;
        int i;
        do { i = Random.Range(0, count); } while (i == last);
        return i;
    }
}