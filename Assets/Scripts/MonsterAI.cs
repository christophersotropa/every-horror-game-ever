using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MonsterAI : MonoBehaviour
{
    public enum State { Idle, Patrol, Chase, Search }

    [Header("References")]
    public Transform player;                    // auto-found by tag "Player" if empty
    public Animator animator;                   // auto-found if empty
    public Transform[] patrolPoints;            // empty objects placed around the map

    [Header("Speeds")]
    public float walkSpeed = 2f;
    public float runSpeed = 5f;

    [Header("Senses")]
    public float sightRange = 20f;
    [Range(0f, 180f)] public float sightAngle = 100f;   // total cone width
    public float hearingRange = 6f;                      // spots a player this close even behind it
    public LayerMask obstructionMask = ~0;               // walls; the Player layer should be unchecked
    public float eyeHeight = 1.6f;

    [Header("Behavior")]
    public float idleTimeAtPoint = 3f;
    public float searchTime = 6f;               // how long it hunts after losing you
    public float attackRange = 1.8f;
    public float attackCooldown = 2f;
    public float killDelay = 0.6f;              // time after the attack starts before the player dies

    public State CurrentState => state;
    public event System.Action<State, State> StateChanged;   // (old state, new state)

    private NavMeshAgent agent;
    private State state = State.Idle;
    private int patrolIndex = 0;
    private float stateTimer = 0f;
    private float lastAttackTime = -999f;
    private Vector3 lastKnownPlayerPos;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
            else Debug.LogWarning("MonsterAI: no player assigned and nothing tagged 'Player'.");
        }

        EnterState(State.Idle);
    }

    void Update()
    {
        bool canSee = CanSeePlayer();
        if (canSee) lastKnownPlayerPos = player.position;

        switch (state)
        {
            case State.Idle: UpdateIdle(canSee); break;
            case State.Patrol: UpdatePatrol(canSee); break;
            case State.Chase: UpdateChase(canSee); break;
            case State.Search: UpdateSearch(canSee); break;
        }

        // Drive the Locomotion blend tree from actual movement speed
        if (animator != null)
            animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
    }

    // ---------- States ----------

    void UpdateIdle(bool canSee)
    {
        if (canSee) { EnterState(State.Chase); return; }

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f) EnterState(State.Patrol);
    }

    void UpdatePatrol(bool canSee)
    {
        if (canSee) { EnterState(State.Chase); return; }

        if (patrolPoints == null || patrolPoints.Length == 0) { EnterState(State.Idle); return; }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            EnterState(State.Idle); // pause at each point
        }
    }

    void UpdateChase(bool canSee)
    {
        if (player == null) return;

        if (canSee)
        {
            agent.SetDestination(player.position);

            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= attackRange) TryAttack();
        }
        else
        {
            // Lost sight: go to where we last saw the player, then search
            EnterState(State.Search);
        }
    }

    void UpdateSearch(bool canSee)
    {
        if (canSee) { EnterState(State.Chase); return; }

        stateTimer -= Time.deltaTime;

        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.3f;
        if (arrived)
        {
            // Look around the area while searching
            transform.Rotate(0f, 60f * Time.deltaTime, 0f);
        }

        if (stateTimer <= 0f) EnterState(State.Patrol);
    }

    void EnterState(State newState)
    {
        State old = state;
        state = newState;

        switch (newState)
        {
            case State.Idle:
                agent.isStopped = true;
                stateTimer = idleTimeAtPoint;
                break;

            case State.Patrol:
                agent.isStopped = false;
                agent.speed = walkSpeed;
                if (patrolPoints != null && patrolPoints.Length > 0)
                    agent.SetDestination(patrolPoints[patrolIndex].position);
                break;

            case State.Chase:
                agent.isStopped = false;
                agent.speed = runSpeed;
                break;

            case State.Search:
                agent.isStopped = false;
                agent.speed = walkSpeed;
                agent.SetDestination(lastKnownPlayerPos);
                stateTimer = searchTime;
                break;
        }

        if (old != newState) StateChanged?.Invoke(old, newState);
    }

    // ---------- Attack ----------

    void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        // Face the player and trigger the animation
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        if (animator != null) animator.SetTrigger("Attack");

        Invoke(nameof(KillPlayer), killDelay);
    }

    void KillPlayer()
    {
        if (player == null) return;

        // If the player got away during the swing, they survive
        if (Vector3.Distance(transform.position, player.position) > attackRange + 1f) return;

        if (GameManager.Instance != null) GameManager.Instance.PlayerDied();
        else Debug.LogWarning("MonsterAI: no GameManager in the scene.", this);
    }

    // Called by GameManager when the player dies
    public void Freeze()
    {
        CancelInvoke();

        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        if (animator != null) animator.SetFloat("Speed", 0f);
        enabled = false;
    }

    // ---------- Senses ----------

    bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPos = player.position + Vector3.up * 1.2f;
        Vector3 toPlayer = targetPos - eyePos;
        float dist = toPlayer.magnitude;

        if (dist > sightRange) return false;

        bool inCone = Vector3.Angle(transform.forward, toPlayer) <= sightAngle * 0.5f;
        bool heard = dist <= hearingRange;
        if (!inCone && !heard) return false;

        // Line of sight: anything on the mask between us and the player blocks it
        if (Physics.Raycast(eyePos, toPlayer.normalized, out RaycastHit hit, dist, obstructionMask, QueryTriggerInteraction.Ignore))
        {
            if (!hit.transform.IsChildOf(player) && hit.transform != player) return false;
        }

        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearingRange);
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}