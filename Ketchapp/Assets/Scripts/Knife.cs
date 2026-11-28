using UnityEngine;

public class Knife : MonoBehaviour
{
    public enum State { Ready, Flying, Stuck, Failed }

    [SerializeField] private float speed = 25f;

    [SerializeField] private Transform tip;
    [SerializeField] private float tipRadius = 0.08f;
    [SerializeField] private float stickDepth = 0.15f;
    [SerializeField] private LayerMask hitMask;
    [SerializeField] private Collider2D bodyCollider;

    [SerializeField] private float fallSpeed = 12f;
    [SerializeField] private float fallSpin = 360f;

    public State CurrentState { get; private set; } = State.Ready;
    private Vector3 tipOffset;
    private Vector3 initialScale;

    private void Awake()
    {
        if (tip == null)
            tip = transform;

        tipOffset = tip.position - transform.position;
        initialScale = transform.localScale;

        if (bodyCollider == null)
            bodyCollider = GetComponentInChildren<Collider2D>(true);

        if (bodyCollider != null) 
           bodyCollider.enabled = false;
    }

    public void ResetKnife(Vector3 position, Quaternion rotation)
    {
        CurrentState = State.Ready;

        if (bodyCollider != null)
            bodyCollider.enabled = false;

        transform.localScale = initialScale;
        transform.SetPositionAndRotation(position, rotation);
    }

    public void PlaceStuck(TargetController target, float angleDeg, float radius)
    {
        Transform root = target.RotatingRoot;

        Quaternion rot = root.rotation * Quaternion.Euler(0f, 0f, angleDeg);
        Vector3 offset = new Vector3(0f, -(radius - stickDepth), 0f) - tipOffset;

        transform.SetPositionAndRotation(target.Center + rot * offset, rot);
        AttachTo(root);

        if (bodyCollider != null)
            bodyCollider.enabled = true;

        CurrentState = State.Stuck;
    }

    public void Launch()
    {
        if (CurrentState != State.Ready)
            return;

        CurrentState = State.Flying;
    }

    private void Update()
    {
        switch (CurrentState)
        {
            case State.Flying:
                Fly();
                break;

            case State.Failed:
                Fall();
                break;
        }
    }

    private void Fly()
    {
        float step = speed * Time.deltaTime;
        Vector2 origin = tip.position;

        RaycastHit2D hit = Physics2D.CircleCast(origin, tipRadius, Vector2.up, step, hitMask);

        if (hit.collider == null)
        {
            transform.position += Vector3.up * step;
            return;
        }

        Knife otherKnife = hit.collider.GetComponentInParent<Knife>();
        if (otherKnife != null && otherKnife != this)
        {
            transform.position += (Vector3)(hit.centroid - origin);
            Fail();
            return;
        }

        TargetController target = hit.collider.GetComponentInParent<TargetController>();
        if (target != null)
        {
            StickTo(target, hit, origin);
            return;
        }

        transform.position += Vector3.up * step;
    }

    private void StickTo(TargetController target, RaycastHit2D hit, Vector2 origin)
    {
        transform.position += (Vector3)(hit.centroid - origin) + Vector3.up * stickDepth;

        AttachTo(target.RotatingRoot);

        if (bodyCollider != null) bodyCollider.enabled = true;

        CurrentState = State.Stuck;
        GameManager.Instance.KnifeStuck();
    }

    private void AttachTo(Transform parent)
    {
        transform.SetParent(parent, true);

        Vector3 ps = parent.lossyScale;
        transform.localScale = new Vector3(
            ps.x != 0f ? initialScale.x / ps.x : initialScale.x,
            ps.y != 0f ? initialScale.y / ps.y : initialScale.y,
            ps.z != 0f ? initialScale.z / ps.z : initialScale.z);
    }

    private void Fail()
    {
        CurrentState = State.Failed;
        GameManager.Instance.KnifeFailed();
    }

    private void Fall()
    {
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
        transform.Rotate(0f, 0f, fallSpin * Time.deltaTime);
    }
}