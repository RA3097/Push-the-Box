using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    public float moveDistance = 1f;
    public float moveSpeed = 5f;

    public LayerMask wallLayer;
    public LayerMask boxLayer;

    private Vector2 moveInput;
    private bool isMoving;

    private PlayerInput inputActions;


    void Awake()
    {
        inputActions = new PlayerInput();
    }

    void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Movement.canceled += ctx => moveInput = Vector2.zero;
    }

    void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        if (isMoving) return;

        Vector3 dir = new Vector3(moveInput.x, 0, moveInput.y);

        if (dir != Vector3.zero)
        {
            AttemptMove(dir);
        }
    }

    void AttemptMove(Vector3 dir)
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, dir, out hit, moveDistance, wallLayer))
            return;

        if (Physics.Raycast(transform.position, dir, out hit, moveDistance, boxLayer))
        {
            Transform box = hit.collider.transform;

            if (!Physics.Raycast(box.position, dir, moveDistance, wallLayer | boxLayer))
            {
                StartCoroutine(Move(box, box.position + dir));
                StartCoroutine(Move(transform, transform.position + dir));
                GameManager.instance.PlayPushSound();
            }
            return;
        }

        StartCoroutine(Move(transform, transform.position + dir));
    }

    System.Collections.IEnumerator Move(Transform obj, Vector3 target)
    {
        isMoving = true;

        Vector3 start = obj.position;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * moveSpeed;
            obj.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        obj.position = target;
        isMoving = false;
    }
}
