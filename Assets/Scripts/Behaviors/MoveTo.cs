using UnityEngine;

public class MoveTo : MonoBehaviour
{
    [SerializeField] float maxSpeed;
    [SerializeField] float acceleration;
    [SerializeField] bool setAngle;
    [SerializeField] Transform target;
    private float velocidadeAtual;
    Vector3 newDir;

    void Update()
    {
        if(target != null)
        {
            Move(target, maxSpeed);

            if (setAngle)
            {
                Angle();
            }
        }
      
    }
    void Move(Transform target, float speed)
    {
        velocidadeAtual += acceleration * Time.deltaTime;
        float dirv = velocidadeAtual * Time.deltaTime;
        newDir = target.position - transform.position;
        if (newDir.magnitude > 0.1f)
        {
            transform.position += newDir.normalized * speed * dirv * Time.deltaTime;
        }

    }
    void Angle()
    {

        transform.rotation = Quaternion.LookRotation(newDir);
    }

    public void SetMaxSpeed(float val) => maxSpeed = val;
    public void SetAcceleration(float val) => acceleration = val;
    public void SetAngleBoll(bool assignment) => setAngle = assignment;
    public void SetTarGet(Transform newTarget)=> target = newTarget;

    public float GetMaxSpeed() => maxSpeed;
    public float GetAcceleration() => acceleration;
    public bool GetSetAngle() => setAngle;
    public Transform GetTarget() => target;


}
