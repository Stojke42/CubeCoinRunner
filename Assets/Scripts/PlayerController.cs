using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float stepDistance = 1.05f;
    [SerializeField] private float stepDuration = 0.22f;
    [SerializeField] private float jumpHeight = 1.75f;
    [SerializeField] private float jumpMoveDistance = 1.25f;
    [SerializeField] private float jumpDuration = 0.58f;
    [SerializeField] private float platformFallLimit = 35.85f;
    [SerializeField] private float groundCheckDistance = 1.05f;
    [SerializeField] private LayerMask groundMask = ~0;

    private Rigidbody rb;
    private Collider bodyCollider;
    private Transform avatarRoot;
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private Vector3 avatarBaseLocalPosition;
    private bool inputEnabled = true;
    private bool isMoving;
    private bool isJumping;
    private bool jumpQueued;
    private bool wasSpaceHeld;
    private bool isFallingOffPlatform;
    private float fallTimer;
    private int lastHorizontalInput = 1;
    private int lastVerticalInput = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        bodyCollider = GetComponent<Collider>();
        platformFallLimit = 35.85f;

        BuildHumanoidAvatar();
    }

    private void Update()
    {
        if (isFallingOffPlatform)
        {
            fallTimer += Time.deltaTime;

            if (fallTimer > 0.8f || transform.position.y < -1.2f)
            {
                TriggerGameOver();
                return;
            }
        }

        if (transform.position.y < -8f)
        {
            TriggerGameOver();
            return;
        }

        if (!inputEnabled)
        {
            return;
        }

        UpdateLastPressedDirections();
        UpdateJumpInput();

        if (jumpQueued && !isJumping && (isMoving || IsGrounded()))
        {
            jumpQueued = false;
            StartJumpFromCurrentPosition();
            return;
        }

        if (isMoving)
        {
            return;
        }

        Vector3 stepDirection = ReadHeldMoveInput();

        if (stepDirection != Vector3.zero && IsGrounded())
        {
            StartCoroutine(Step(stepDirection));
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;

        if (!enabled)
        {
            rb.velocity = Vector3.zero;
        }
    }

    private Vector3 ReadHeldMoveInput()
    {
        int horizontal = ReadAxis(
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow),
            Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow),
            lastHorizontalInput);

        int vertical = ReadAxis(
            Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow),
            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow),
            lastVerticalInput);

        return new Vector3(horizontal, 0f, vertical).normalized;
    }

    private void UpdateLastPressedDirections()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            lastHorizontalInput = -1;
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            lastHorizontalInput = 1;
        }

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            lastVerticalInput = -1;
        }

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            lastVerticalInput = 1;
        }
    }

    private int ReadAxis(bool negativeHeld, bool positiveHeld, int lastPressed)
    {
        if (negativeHeld && positiveHeld)
        {
            return lastPressed;
        }

        if (negativeHeld)
        {
            return -1;
        }

        if (positiveHeld)
        {
            return 1;
        }

        return 0;
    }

    private IEnumerator Step(Vector3 direction)
    {
        isMoving = true;
        isJumping = false;
        rb.velocity = Vector3.zero;

        Quaternion startRotation = avatarRoot.rotation;
        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        Vector3 start = rb.position;
        Vector3 end = start + direction * stepDistance;

        for (float elapsed = 0f; elapsed < stepDuration; elapsed += Time.deltaTime)
        {
            if (jumpQueued)
            {
                isMoving = false;
                yield break;
            }

            float t = Mathf.Clamp01(elapsed / stepDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            float lift = Mathf.Sin(t * Mathf.PI) * 0.12f;
            float swing = Mathf.Sin(t * Mathf.PI) * 28f;

            rb.MovePosition(Vector3.Lerp(start, end, eased));
            avatarRoot.rotation = Quaternion.Slerp(startRotation, targetRotation, eased);
            avatarRoot.localPosition = avatarBaseLocalPosition + Vector3.up * lift;
            SetLimbPose(swing);

            yield return null;
        }

        rb.MovePosition(end);
        avatarRoot.rotation = targetRotation;
        ResetPose();
        isMoving = false;

        if (IsPastPlatformEdge())
        {
            BeginFall(direction);
        }
    }

    private IEnumerator Jump(Vector3 direction)
    {
        isMoving = true;
        isJumping = true;
        rb.velocity = Vector3.zero;

        Vector3 start = rb.position;
        Vector3 end = start + direction * jumpMoveDistance;
        Quaternion startRotation = avatarRoot.rotation;
        Quaternion targetRotation = direction == Vector3.zero ? startRotation : Quaternion.LookRotation(direction, Vector3.up);

        for (float elapsed = 0f; elapsed < jumpDuration; elapsed += Time.deltaTime)
        {
            float t = Mathf.Clamp01(elapsed / jumpDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            float height = Mathf.Sin(t * Mathf.PI) * jumpHeight;
            float anticipation = t < 0.18f ? -Mathf.Sin(t / 0.18f * Mathf.PI) * 0.16f : 0f;

            rb.MovePosition(Vector3.Lerp(start, end, eased) + Vector3.up * height);
            avatarRoot.rotation = Quaternion.Slerp(startRotation, targetRotation, eased);
            avatarRoot.localPosition = avatarBaseLocalPosition + Vector3.up * anticipation;
            SetJumpPose(t);

            yield return null;
        }

        rb.MovePosition(end);
        avatarRoot.rotation = targetRotation;
        ResetPose();
        isMoving = false;
        isJumping = false;

        if (IsPastPlatformEdge())
        {
            BeginFall(direction);
        }
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
    }

    private bool IsPastPlatformEdge()
    {
        return Mathf.Abs(transform.position.x) > platformFallLimit || Mathf.Abs(transform.position.z) > platformFallLimit;
    }

    private void BeginFall(Vector3 direction)
    {
        inputEnabled = false;
        isMoving = false;
        isJumping = false;
        jumpQueued = false;
        isFallingOffPlatform = true;
        fallTimer = 0f;
        rb.useGravity = true;

        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        rb.velocity = direction.normalized * 2.4f + Vector3.down * 2.2f;
    }

    private void TriggerGameOver()
    {
        inputEnabled = false;
        isMoving = false;
        isJumping = false;
        jumpQueued = false;
        isFallingOffPlatform = false;
        rb.velocity = Vector3.zero;
        GameManager.Instance.GameOver();
    }

    private void StartJumpFromCurrentPosition()
    {
        Vector3 direction = ReadHeldMoveInput();

        StopAllCoroutines();
        rb.velocity = Vector3.zero;
        ResetPose();
        isMoving = false;
        isJumping = false;

        StartCoroutine(Jump(direction));
    }

    private void UpdateJumpInput()
    {
        bool spaceHeld = Input.GetKey(KeyCode.Space);

        if (spaceHeld && !wasSpaceHeld)
        {
            jumpQueued = true;
        }

        wasSpaceHeld = spaceHeld;
    }

    private void BuildHumanoidAvatar()
    {
        Renderer cubeRenderer = GetComponent<Renderer>();

        if (cubeRenderer != null)
        {
            cubeRenderer.enabled = false;
        }

        avatarRoot = new GameObject("Humanoid Avatar").transform;
        avatarRoot.SetParent(transform, false);
        avatarRoot.localPosition = new Vector3(0f, -0.48f, 0f);
        avatarBaseLocalPosition = avatarRoot.localPosition;

        Material shirt = CreateMaterial("Avatar Shirt", new Color(0.12f, 0.42f, 0.9f));
        Material skin = CreateMaterial("Avatar Skin", new Color(0.95f, 0.72f, 0.52f));
        Material pants = CreateMaterial("Avatar Pants", new Color(0.08f, 0.12f, 0.18f));

        CreatePart("Torso", PrimitiveType.Capsule, avatarRoot, new Vector3(0f, 0.98f, 0f), new Vector3(0.58f, 0.48f, 0.58f), shirt);
        CreatePart("Head", PrimitiveType.Sphere, avatarRoot, new Vector3(0f, 1.65f, 0f), new Vector3(0.45f, 0.45f, 0.45f), skin);

        leftArm = CreatePart("Left Arm", PrimitiveType.Capsule, avatarRoot, new Vector3(-0.48f, 0.94f, 0f), new Vector3(0.18f, 0.34f, 0.18f), skin);
        rightArm = CreatePart("Right Arm", PrimitiveType.Capsule, avatarRoot, new Vector3(0.48f, 0.94f, 0f), new Vector3(0.18f, 0.34f, 0.18f), skin);
        leftLeg = CreatePart("Left Leg", PrimitiveType.Capsule, avatarRoot, new Vector3(-0.2f, 0.28f, 0f), new Vector3(0.2f, 0.35f, 0.2f), pants);
        rightLeg = CreatePart("Right Leg", PrimitiveType.Capsule, avatarRoot, new Vector3(0.2f, 0.28f, 0f), new Vector3(0.2f, 0.35f, 0.2f), pants);
    }

    private Transform CreatePart(string partName, PrimitiveType type, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().material = material;

        Collider partCollider = part.GetComponent<Collider>();

        if (partCollider != null)
        {
            Destroy(partCollider);
        }

        return part.transform;
    }

    private Material CreateMaterial(string materialName, Color color)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = materialName;
        material.color = color;
        material.SetFloat("_Glossiness", 0.12f);
        return material;
    }

    private void SetLimbPose(float swing)
    {
        leftArm.localRotation = Quaternion.Euler(swing, 0f, 10f);
        rightArm.localRotation = Quaternion.Euler(-swing, 0f, -10f);
        leftLeg.localRotation = Quaternion.Euler(-swing * 0.8f, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(swing * 0.8f, 0f, 0f);
    }

    private void SetJumpPose(float t)
    {
        float armRaise = Mathf.Sin(t * Mathf.PI) * -80f;
        float legTuck = Mathf.Sin(t * Mathf.PI) * 28f;

        leftArm.localRotation = Quaternion.Euler(armRaise, 0f, 18f);
        rightArm.localRotation = Quaternion.Euler(armRaise, 0f, -18f);
        leftLeg.localRotation = Quaternion.Euler(legTuck, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(legTuck, 0f, 0f);
    }

    private void ResetPose()
    {
        avatarRoot.localPosition = avatarBaseLocalPosition;
        leftArm.localRotation = Quaternion.Euler(0f, 0f, 10f);
        rightArm.localRotation = Quaternion.Euler(0f, 0f, -10f);
        leftLeg.localRotation = Quaternion.identity;
        rightLeg.localRotation = Quaternion.identity;
    }
}
