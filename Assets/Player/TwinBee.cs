using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    void Start()
    {
        
    }
    void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
    }

    void FixedUpdate()
    {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Enemy>(out _))
        {
            GameManager.Instance.GameOver();
            gameObject.SetActive(false); // oculta la nave; OnDisable ya desactiva los inputs
        }
    }
    
    void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

}
