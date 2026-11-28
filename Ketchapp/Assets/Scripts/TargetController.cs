using UnityEngine;

public class TargetController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D targetRb;
    [SerializeField] private CircleCollider2D circle;

    [SerializeField] private float speed;

    [SerializeField]
    private AnimationCurve speedCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.25f, 1.7f),
        new Keyframe(0.5f, 1f),
        new Keyframe(0.75f, 0.3f),
        new Keyframe(1f, 1f));

    [SerializeField] private float curveDuration = 4f;

    private float currentSpeed;
    private float variation;
    private float time;

    public Transform RotatingRoot => targetRb.transform;
    public float Radius => circle.radius * Mathf.Abs(circle.transform.lossyScale.x);
    public Vector3 Center => circle.transform.TransformPoint(circle.offset);

    private void Awake()
    {
        if (circle == null)
            circle = GetComponentInChildren<CircleCollider2D>();

        currentSpeed = speed;
    }

    private void FixedUpdate()
    {
        time += Time.fixedDeltaTime;

        float multiplier = 1f;

        if (curveDuration > 0f && variation > 0f)
        {
            float t = (time % curveDuration) / curveDuration;
            multiplier = Mathf.Lerp(1f, speedCurve.Evaluate(t), variation);
        }

        targetRb.MoveRotation(targetRb.rotation + currentSpeed * multiplier * Time.fixedDeltaTime);
    }

    public void ResetTarget()
    {
        time = 0f;
        targetRb.rotation = 0f;
        targetRb.transform.rotation = Quaternion.identity;
    }

    public void ApplyDifficulty(float signedSpeed, float speedVariation)
    {
        currentSpeed = signedSpeed;
        variation = Mathf.Clamp01(speedVariation);
    }
}