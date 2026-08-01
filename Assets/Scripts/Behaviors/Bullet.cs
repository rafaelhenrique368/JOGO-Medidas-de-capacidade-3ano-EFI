using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] bool gravity;
    [SerializeField] bool x;
    [SerializeField] bool y;
    [SerializeField] bool z;
    private Rigidbody rb;

    private void Start()
    {
        rb = gameObject.AddComponent<Rigidbody>();

    }

    void Update()
    {
        rb.useGravity = gravity;
        if (x)
        {
            Move(Vector3.right, speed);
        }
        if (y)
        {
            Move(Vector3.up, speed);
        }
        if (z)
        {
            Move(Vector3.forward, speed);
        }
    }
    void Move(Vector3 dir, float speed)
    {
        transform.Translate(dir * speed * Time.deltaTime);
    }

    public void SetSpeed(float val) => speed = val;
    public void SetUseGravity(bool assignment)=> gravity = assignment;
   

    public float GetSpeed() => speed;
    public bool GetUseGravity() => gravity;
    public Rigidbody GetRigidbody() => rb;
}
