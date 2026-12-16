using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
public class TopDownRigid : MonoBehaviour, IDamageable
{
    #region Inspector
    [SerializeField] int power;
    [SerializeField] float attackCoolTime;

    [Header("MoveConfig")]
    [SerializeField] float moveSpeed = 3;
    [SerializeField] float bodyRotationSpeed = 10;
    [SerializeField] float jumpForce = 5;

    [Header("GroundLayerConfig")]
    [SerializeField] LayerMask jumpLayer;
    [SerializeField] LayerMask attackLayer;
    #endregion

    Rigidbody rb;
    int health;
    int winCount;

    bool inAir;

    #region ForPlayerMove
    PlayerInput input;
    InputAction move, jump, attack;
    InputActionMap playerMoveMap;
    CapsuleCollider cc;
    GameObject cam;
    Vector3 moveDir;
    //Animator anim, camAnim;
    #endregion

    #region ForPlayerSelect
    InputAction rotate;
    InputActionMap playerSelectMap;
    float y;
    #endregion

    void Awake()
    {
        input = GetComponent<PlayerInput>();
        playerMoveMap = input.actions.FindActionMap("Player");
        playerSelectMap = input.actions.FindActionMap("Select");
        #region PlayerMove_ActionMap
        move = input.actions["Player/Move"];
        jump = input.actions["Player/Jump"];
        attack = input.actions["Player/Attack"];
        #endregion
        #region PlayerSelect_ActionMap
        rotate = input.actions["Select/Rotate"];
        #endregion

        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        cc = GetComponent<CapsuleCollider>();

        UpdateCamera();

        //anim = GetComponentInChildren<Animator>();
        //camAnim = cam.GetComponent<Animator>();
    }

    #region InputSystem
    void OnEnable()
    {
        jump.performed += OnJump;
        attack.performed += OnAttack;
    }
    void OnDisable()
    {
        jump.performed -= OnJump;
        attack.performed -= OnAttack;
    }
    //PlayerInputAction
    void OnJump(InputAction.CallbackContext context)
    {
        if (inAir) return;
        //verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * -gravity);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    void OnAttack(InputAction.CallbackContext context)
    {
        if (Physics.SphereCast(transform.position + new Vector3(0, cc.height/2, 0), cc.radius*2, transform.forward, out RaycastHit hit, 2, attackLayer, QueryTriggerInteraction.Ignore))
        {
            if(hit.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.DamageAction(gameObject, power);
            }
        }
    }
    #endregion

    void Update()
    {
        if (input.currentActionMap == playerMoveMap)
        {
            InAirCheck();
            GetCameraDirection();
            RotationBody(); //ボディの回転
            //SetAnimation();
        }
        else if (input.currentActionMap == playerSelectMap)
        {
            y -= rotate.ReadValue<float>();
            transform.rotation = Quaternion.Euler(0, y, 0);
        }
    }

    void FixedUpdate()
    {
        if (input.currentActionMap == playerMoveMap)
        {
            Move();
        }
    }

    #region Calculation
    void InAirCheck()
    {
        inAir = !Physics.CheckSphere(transform.position + new Vector3(0, cc.radius - 0.01f, 0), cc.radius, jumpLayer, QueryTriggerInteraction.Ignore);
    }
    void GetCameraDirection()
    {
        Vector3 camForward = cam.transform.forward; camForward.y = 0f; camForward.Normalize();
        Vector3 camRight = cam.transform.right; camRight.y = 0f; camRight.Normalize();
        Vector2 input_Move = move.ReadValue<Vector2>();
        moveDir = camForward * input_Move.y + camRight * input_Move.x;
        moveDir.Normalize();
    }
    void Move()
    {
        if(!inAir)
        {
            float x = moveDir.x * moveSpeed;
            float y = rb.linearVelocity.y;
            float z = moveDir.z * moveSpeed;
            rb.linearVelocity = new Vector3(x, y, z);
        }
        else
        {
            rb.AddForce(moveDir * moveSpeed, ForceMode.Force);
        }
    }
    void RotationBody()
    {
        if (moveDir == Vector3.zero) return;
        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, bodyRotationSpeed * Time.deltaTime);
    }
    /*
    void SetAnimation()
    {
        if (anim != null)
        {
            float x = moveInput.x * (isSprint ? 2 : 1);
            float y = moveInput.y * (isSprint ? 2 : 1);
            anim.SetFloat("SpeedX", x);
            anim.SetFloat("SpeedY", y);
            anim.SetBool("IsCrouch", isCrouch);
        }

        if (camAnim != null)
        {
            camAnim.SetBool("IsMove", moveInput.x != 0 || moveInput.y != 0);
            camAnim.SetFloat("BobSpeed", isSprint ? 2 : 1);
        }
    }
    */
    #endregion

    #region ForeignMethod
    public void SetBodyRotation(float angle)
    {
        y = angle;
    }
    public void SetHealth(int damage)
    {
        health -= damage;
    }
    public void GainWinCount()
    {
        winCount++;
    }
    public void UpdateCamera()
    {
        cam = Camera.main.gameObject;
    }
    public void Teleport(Vector3 position, Quaternion rotation)
    {
        // 速度をリセット(前のラウンドの慣性が残らないように)
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Rigidbody と Transform の両方に反映
        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);

        // 選択画面用の回転値も合わせておく
        y = rotation.eulerAngles.y;
    }
    public void DamageAction(GameObject objInfo, int power)
    {
        Vector3 impactDirection = transform.position - objInfo.transform.position;
        impactDirection += new Vector3(0, 0.4f, 0);
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(impactDirection.normalized * power, ForceMode.Impulse);
    }
    #endregion

    void OnDrawGizmosSelected()
    {
        if (cc == null) return;
        Gizmos.color = Physics.CheckSphere(transform.position + new Vector3(0, cc.radius - 0.01f, 0), cc.radius, jumpLayer, QueryTriggerInteraction.Ignore) ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position + new Vector3(0, cc.radius, 0), cc.radius);
    }
}