using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CardboardPlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float sprintMultiplier = 1.5f;
    public float gravity = -9.81f;
    public float groundedStickVelocity = -2f;

    [Header("Optional Snap Turn")]
    public bool allowSnapTurn = true;
    public float snapAngle = 45f;
    public float turnCooldown = 0.25f;

    [Header("Optional Telemetry / Testing")]
    public bool logMovementEvents = false;
    public float moveLogInterval = 1.0f;

    public event Action<Vector3> OnPlayerMoved;
    public event Action OnInteractPressed;

    private CharacterController _controller;
    private float _verticalVelocity;
    private float _nextTurnTime;
    private float _nextLogTime;
    private Vector3 _spawnPosition;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
        _spawnPosition = transform.position;
    }

    private void Update()
    {
        ReadMoveAndTurn(out Vector2 moveInput, out float turnInput, out bool sprint);
        MoveCharacter(moveInput, sprint);
        HandleSnapTurn(turnInput);
        HandleUtilityKeys();
    }

    private void ReadMoveAndTurn(out Vector2 moveInput, out float turnInput, out bool sprint)
    {
        moveInput = Vector2.zero;
        turnInput = 0f;
        sprint = false;

        var kb = Keyboard.current;
        if (kb != null)
        {
            float h = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) -
                      (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
            float v = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) -
                      (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
            moveInput = new Vector2(h, v);

            turnInput = (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f);
            sprint = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
        }

        var pad = Gamepad.current;
        if (pad != null)
        {
            Vector2 stick = pad.leftStick.ReadValue();
            Vector2 dpad = pad.dpad.ReadValue();
            Vector2 padMove = stick.sqrMagnitude > dpad.sqrMagnitude ? stick : dpad;
            if (padMove.sqrMagnitude > moveInput.sqrMagnitude)
                moveInput = padMove;

            if (Mathf.Approximately(turnInput, 0f))
                turnInput = pad.rightStick.x.ReadValue();

            sprint |= pad.buttonEast.isPressed || pad.buttonNorth.isPressed;
        }

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    private void MoveCharacter(Vector2 moveInput, bool sprint)
    {
        Transform refTransform = cameraTransform != null ? cameraTransform : transform;

        Vector3 forward = refTransform.forward;
        Vector3 right = refTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 wishDir = (forward * moveInput.y) + (right * moveInput.x);
        float speed = moveSpeed * (sprint ? sprintMultiplier : 1f);

        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = groundedStickVelocity;
        else
            _verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = wishDir * speed;
        velocity.y = _verticalVelocity;

        _controller.Move(velocity * Time.deltaTime);

        if (wishDir.sqrMagnitude > 0.001f && logMovementEvents && Time.time >= _nextLogTime)
        {
            _nextLogTime = Time.time + moveLogInterval;
            OnPlayerMoved?.Invoke(transform.position);
        }
    }

    private void HandleSnapTurn(float turnInput)
    {
        if (!allowSnapTurn || Mathf.Abs(turnInput) < 0.5f || Time.time < _nextTurnTime)
            return;

        transform.Rotate(0f, Mathf.Sign(turnInput) * snapAngle, 0f, Space.World);
        _nextTurnTime = Time.time + turnCooldown;
    }

    private void HandleUtilityKeys()
    {
        var kb = Keyboard.current;
        var pad = Gamepad.current;

        bool interact = (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) ||
                        (pad != null && pad.buttonSouth.wasPressedThisFrame);
        if (interact)
            OnInteractPressed?.Invoke();

        bool reset = kb != null && kb.rKey.wasPressedThisFrame;
        if (reset)
        {
            _controller.enabled = false;
            transform.position = _spawnPosition;
            _verticalVelocity = 0f;
            _controller.enabled = true;
        }
    }
}