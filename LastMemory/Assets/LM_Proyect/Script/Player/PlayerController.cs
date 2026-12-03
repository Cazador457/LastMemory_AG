using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private RavenInputActions RavenInput;

    [SerializeField] private CharacterController playerController;
    [SerializeField] private Transform Camera;
    private SlotFarm CurrentSlot;

    public float speed = 5f;
    public float sprint = 7f;
    public float sensity = 200;
    private float XRotation = 0f;

    private Vector3 verticalVelocity;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float fallGravityMultipler = 2f;
    private bool IsGrounded;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float jumpCutMultipler = 2f;


    public Animator HandAmtr_R;
    public Animator HandAmtr_L;

    bool Defend;
    bool IsSearch=false;


    public float health = 50f;
    public Transform respawnPos;

    void Start()
    {
        playerController=GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Movement();
        ActionsGame();
        Loock();
    }
    private void Movement()
    {
        IsGrounded = playerController.isGrounded;
        if (IsGrounded && verticalVelocity.y < 0) 
            verticalVelocity.y = -2f;

        Vector2 movement = RavenInput.move;
        Vector3 FinalDirectoion = (transform.forward * movement.y) + (transform.right * movement.x);
        playerController.Move(FinalDirectoion * speed * Time.deltaTime);

        float currentVelocity = gravity;
        if (verticalVelocity.y < 0) currentVelocity *= fallGravityMultipler;

        verticalVelocity.y += currentVelocity * Time.deltaTime;
        playerController.Move(verticalVelocity*Time.deltaTime);
    }
    private void Loock()
    {
        Vector2 look = RavenInput.look;
        float MouseX = look.x * sensity * Time.deltaTime;
        float MouseY = look.y * sensity * Time.deltaTime;
        //Body Rotate
        transform.Rotate(Vector3.up * MouseX);
        //Camera Rota
        XRotation += MouseY;
        XRotation = Mathf.Clamp(XRotation, -75f, 75f);
        Camera.localRotation = Quaternion.Euler(XRotation, 0f, 0f);
    }
    private void ActionsGame()
    {
        if (RavenInput.SprintHeld) Sprint();
        if (RavenInput.SprintReleased) speed = 5f;

        // DEFENDER
        if (RavenInput.DefendPressed)
            HandAmtr_L.SetBool("Defend", true);
            
        if (RavenInput.DefendReleased)
            HandAmtr_L.SetBool("Defend", false);
        // JUMP CUT
        if (RavenInput.JumpReleased && verticalVelocity.y > 0)
            verticalVelocity.y /= jumpCutMultipler;
    }
    private void Jump()
    {
        if (playerController.isGrounded)
            verticalVelocity.y += Mathf.Sqrt(jumpForce * -2f * gravity);
    }
    private void Attack()
    {
        HandAmtr_R.Play("atk");
    }
    private void Sprint()
    {
        speed = sprint;
    }

    private void Interact()
    {
        if (CurrentSlot == null)
            return;

        CurrentSlot.Interact();
    }
    private void Search()
    {
        if (!IsSearch)
        {
            Debug.Log(IsSearch);
            IsSearch = true;
        }
        else if (IsSearch)
        {
            Debug.Log(IsSearch);
            IsSearch = false;
        }
    }

    private void OnEnable()
    {
        RavenInput.JumpPerformed += Jump;
        RavenInput.AttackPerformed += Attack;
        RavenInput.SprintPerformed += Sprint;
        RavenInput.InteractPerformed += Interact;
        RavenInput.SearchPerformed += Search;
    }
    private void OnDisable()
    {
        RavenInput.JumpPerformed -= Jump;
        RavenInput.AttackPerformed -= Attack;
        RavenInput.SprintPerformed -= Sprint;
        RavenInput.InteractPerformed -= Interact;
        RavenInput.SearchPerformed -= Search;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            GetComponent<CharacterController>().enabled = false;
            transform.position = respawnPos.position;
            GetComponent<CharacterController>().enabled = true;
            health = 50f;
        }
    }
    public void SetCurrentSlot(SlotFarm slot)
    {
        CurrentSlot = slot;
    }

    public void RemoveCurrentSlot(SlotFarm slot)
    {
        if (CurrentSlot == slot)
            CurrentSlot = null;
    }
}
