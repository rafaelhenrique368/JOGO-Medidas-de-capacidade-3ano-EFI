using UnityEngine;
public enum Control {Left, Right, Jump};
public class Platform_ : MonoBehaviour
{
    private CharacterController cc;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    [SerializeField] float maxSpeed = 2.0f;
    [SerializeField] float jumpStrenth = 1.0f;
    [SerializeField] bool useGravity;
    [SerializeField] float gravityValue = -9.81f;
    [SerializeField] bool doubleJump;
    [SerializeField] bool controll = true;
    int counterJump;
    Vector3 dir = new Vector3(0, 0, 0);
    private void Start()
    {
        gameObject.AddComponent<CharacterController>();
        cc =  GetComponent<CharacterController>();
        if (doubleJump)
        {
            counterJump = 2;
        }
    }

    void Update()
    {

        if (useGravity)
        {
            ExecuteGavity();
        }
        groundedPlayer = cc.isGrounded;
        if (controll)
        {
            dir.x = Input.GetAxis("Horizontal");
        }

        Move();
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow))
        {
            if (groundedPlayer && doubleJump == false)
            {
                Jump(jumpStrenth);
            }

            if (doubleJump && counterJump > 0)
            {
                Jump(jumpStrenth);
                counterJump--;
            }
        }


    }
   
    void Move()
    {
        cc.Move(dir * Time.deltaTime * maxSpeed);
    }
    void Jump(float jumpHeight)
    {
        playerVelocity.y += Mathf.Sqrt(jumpHeight * -3.0f * gravityValue);
    }
    public void SimulateControl(string control)
    {
        if(this.enabled)
        {
            switch (control)
            {

                case "Left":

                    dir.x = -1;
                    Move();

                    break;

                case "Right":

                    dir.x = 1;
                    Move();

                    break;

                case "Jump":

                    if (groundedPlayer && doubleJump == false)
                    {
                        Jump(jumpStrenth);
                    }

                    if (doubleJump && counterJump > 0)
                    {
                        Jump(jumpStrenth);
                        counterJump--;
                    }

                    break;

            }

        }
       
    }
    public void SetSpeed(float val)
    {
        maxSpeed = val;
    }
    void ExecuteGavity()
    {
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
            counterJump = 2;


        }
        playerVelocity.y += gravityValue * Time.deltaTime;
        cc.Move(playerVelocity * Time.deltaTime);
    }



    public void SetMaxSpeed(float val) => maxSpeed = val;
    public void SetJumpStrenth(float val) => jumpStrenth = val;
    public void SetUseGravity(bool assignment)=> useGravity = assignment;
    public void SetGravityValue(float val) => gravityValue = val;
    public void DoubleJump(bool assignment) => doubleJump = assignment;
    public void GroundedPlayer(bool assignment) => groundedPlayer = assignment;

    public float GetMaxSpeed() => maxSpeed;
    public float GetJumpStrenth() => jumpStrenth;
    public bool GetUseGravity() => useGravity;
    public float GetGravityValue() => gravityValue;
    public bool DoubleJump() => doubleJump;
    public bool GetGroundedPlayer() => groundedPlayer;
    public CharacterController GetCharacterController() => cc;
}
