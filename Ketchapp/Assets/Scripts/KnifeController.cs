using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.Pool;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class KnifeController : MonoBehaviour
{
    [SerializeField] private Knife knifePrefab;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private float throwCooldown = 1.0f;
    [SerializeField] private float startThrowDelay = 0.5f;

    [SerializeField] private float minObstacleGap = 30f;
    [SerializeField] private float spawnClearAngle = 30f;

    [SerializeField] private int poolDefaultCapacity = 10;
    [SerializeField] private int poolMaxSize = 50;

    float currentTimer = 0.0f;
    bool blockThrow;

    private ObjectPool<Knife> pool;
    private readonly List<Knife> inUse = new List<Knife>();
    private Knife ready;

    private void Awake()
    {
        pool = new ObjectPool<Knife>(
            createFunc: () => Instantiate(knifePrefab, transform),
            actionOnGet: knife => knife.gameObject.SetActive(true),
            actionOnRelease: knife =>
            {
                knife.gameObject.SetActive(false);
                knife.transform.SetParent(transform, false);
            },
            actionOnDestroy: knife => Destroy(knife.gameObject),
            collectionCheck: false,
            defaultCapacity: poolDefaultCapacity,
            maxSize: poolMaxSize);
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += OnFingerDown;
    }

    private void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;

        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (blockThrow)
        {
            currentTimer -= Time.deltaTime;

            if (currentTimer <= 0.0f)
            {
                currentTimer = 0.0f;
                blockThrow = false;
            }
        }
    }

    public void PrepareLevel(TargetController target, int obstacleCount, int seed)
    {
        foreach (Knife knife in inUse)
        {
            pool.Release(knife);
        }

        inUse.Clear();
        ready = null;

        blockThrow = startThrowDelay > 0.0f;
        currentTimer = startThrowDelay;

        SpawnObstacles(target, obstacleCount, seed);
        SpawnReady();
    }

    private void SpawnReady()
    {
        if (GameManager.Instance.KnivesAmt <= 0)
            return;

        Knife knife = pool.Get();

        inUse.Add(knife);
        knife.ResetKnife(spawnPoint.position, spawnPoint.rotation);
        ready = knife;
    }

    private void SpawnObstacles(TargetController target, int count, int seed)
    {
        if (count <= 0)
            return;

        System.Random rng = new System.Random(seed);
        List<float> angles = new List<float>();

        int attempts = 0;
        while (angles.Count < count && attempts++ < 300)
        {
            float angle = (float)(rng.NextDouble() * 360.0);

            if (Mathf.Abs(Mathf.DeltaAngle(angle, 0f)) < spawnClearAngle)
                continue;

            bool ok = true;
            foreach (float other in angles)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(angle, other)) < minObstacleGap)
                {
                    ok = false;
                    break;
                }
            }

            if (ok)
                angles.Add(angle);
        }

        foreach (float a in angles)
        {
            Knife knife = pool.Get();

            inUse.Add(knife);

            knife.ResetKnife(spawnPoint.position, spawnPoint.rotation);
            knife.PlaceStuck(target, a, target.Radius);
        }
    }

    private void OnFingerDown(Finger finger)
    {
        if (finger.index != 0)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        ThrowKnife();
    }

    private void ThrowKnife()
    {
        if (blockThrow || ready == null)
            return;

        if (GameManager.Instance.CanThrow())
        {
            BlockThrow();
            GameManager.Instance.KnifeUsed();

            Knife knife = ready;

            ready = null;
            knife.Launch();

            SpawnReady();
        }
    }

    private void BlockThrow()
    {
        blockThrow = true;
        currentTimer = throwCooldown;
    }
}