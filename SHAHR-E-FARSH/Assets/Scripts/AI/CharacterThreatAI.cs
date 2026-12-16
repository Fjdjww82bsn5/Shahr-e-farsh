using UnityEngine;
using UnityEngine.AI;

namespace ShahrEFarsh
{
    /// <summary>Pejman's stealth/chase brain. NavMeshAgent is optional; direct movement is a safe blockout fallback.</summary>
    public sealed class CharacterThreatAI : MonoBehaviour
    {
        public enum BrainState { Idle, Suspicious, Searching, Chasing, Stunned }
        [Header("Target and perception")]
        [SerializeField] Transform target;
        [SerializeField] float sightRange = 13f, hearingRange = 9f, fieldOfView = 105f;
        [SerializeField] float searchDuration = 7f, moveSpeed = 2.25f, chaseSpeed = 3.8f;
        [SerializeField] LayerMask obstructionMask = ~0;
        NavMeshAgent agent;
        BrainState state = BrainState.Idle;
        Vector3 lastKnown;
        float stateTimer, stunTimer, captureCooldown;
        bool configured;
        public BrainState State => state;
        public float AlertLevel { get; private set; }

        void OnEnable() { NoiseEventBus.NoiseEmitted += OnNoiseHeard; }
        void OnDisable() { NoiseEventBus.NoiseEmitted -= OnNoiseHeard; }
        void OnNoiseHeard(Vector3 point, float radius, GameObject source)
        {
            if (!configured || source == gameObject) return;
            if (Vector3.Distance(transform.position, point) <= radius && state != BrainState.Chasing && state != BrainState.Stunned)
            { lastKnown = point; state = BrainState.Suspicious; stateTimer = searchDuration; }
        }
        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (agent) { agent.speed = moveSpeed; agent.stoppingDistance = 1.35f; }
        }
        public void Configure(Transform player)
        {
            target = player; configured = player != null;
            if (agent && agent.isOnNavMesh) agent.isStopped = false;
        }
        void Update()
        {
            if (!configured || !target || (GameManager.Instance && GameManager.Instance.State != GameState.Playing)) return;
            if (captureCooldown > 0f) captureCooldown -= Time.deltaTime;
            if (state == BrainState.Stunned)
            {
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0) { state = BrainState.Searching; stateTimer = searchDuration; }
                return;
            }
            bool hidden = target.GetComponent<PlayerStealth>() && target.GetComponent<PlayerStealth>().IsHidden;
            if (hidden && state == BrainState.Chasing) { lastKnown = target.position; state = BrainState.Searching; stateTimer = searchDuration; }
            Vector3 delta = target.position - transform.position;
            float distance = delta.magnitude;
            bool inFov = distance <= sightRange && Vector3.Angle(transform.forward, delta) <= fieldOfView * .5f;
            bool blocked = distance > .1f && Physics.Raycast(transform.position + Vector3.up * 1.45f, delta.normalized, distance, obstructionMask, QueryTriggerInteraction.Ignore);
            bool visible = !hidden && inFov && !blocked;
            var motor = target.GetComponent<PlayerMotor>();
            float audibleRadius = motor ? Mathf.Max(hearingRange, motor.NoiseRadius) : 0f;
            bool heard = !hidden && motor && motor.IsMoving && distance <= audibleRadius;
            AlertLevel = Mathf.MoveTowards(AlertLevel, visible ? 1f : heard ? .68f : state == BrainState.Searching || state == BrainState.Suspicious ? .38f : 0f, Time.deltaTime * (visible ? 1.8f : .45f));
            if (visible || heard)
            {
                lastKnown = target.position;
                state = visible ? BrainState.Chasing : BrainState.Suspicious;
                stateTimer = searchDuration;
            }
            switch (state)
            {
                case BrainState.Chasing:
                    MoveTo(target.position, chaseSpeed);
                    if (distance > sightRange * 1.7f) { state = BrainState.Searching; stateTimer = searchDuration; }
                    else if (distance < 1.45f && captureCooldown <= 0f) { state = BrainState.Searching; stateTimer = 2f; captureCooldown = 3.5f; GameManager.Instance?.RegisterCapture(); }
                    break;
                case BrainState.Suspicious:
                    MoveTo(lastKnown, moveSpeed);
                    stateTimer -= Time.deltaTime;
                    if (stateTimer <= 0) { state = BrainState.Searching; stateTimer = searchDuration; }
                    break;
                case BrainState.Searching:
                    MoveTo(lastKnown, moveSpeed * .75f);
                    stateTimer -= Time.deltaTime;
                    if (stateTimer <= 0) state = BrainState.Idle;
                    break;
            }
        }
        void MoveTo(Vector3 point, float speed)
        {
            Vector3 flat = point - transform.position; flat.y = 0;
            if (flat.sqrMagnitude > .05f)
            {
                Quaternion look = Quaternion.LookRotation(flat.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 4f);
            }
            if (agent)
            {
                agent.speed = speed;
                if (agent.isOnNavMesh) { agent.isStopped = false; agent.SetDestination(point); return; }
            }
            Vector3 step = flat.normalized * speed * Time.deltaTime;
            if (!Physics.CapsuleCast(transform.position + Vector3.up * .25f, transform.position + Vector3.up * 1.55f, .28f, step.normalized, step.magnitude, obstructionMask, QueryTriggerInteraction.Ignore))
                transform.position += step;
        }
        public void Stun(float seconds)
        {
            stunTimer = Mathf.Max(1f, seconds); state = BrainState.Stunned;
            if (agent && agent.isOnNavMesh) agent.isStopped = true;
        }
    }
}
