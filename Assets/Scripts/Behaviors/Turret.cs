using UnityEngine;

public class Turret : MonoBehaviour
{
    Vector3 newDir;
    [SerializeField] Transform target;

    void Update()
    {
        Loock(target);
    }
    void Loock(Transform target)
    {
        newDir = target.position - transform.position;

        transform.rotation = Quaternion.LookRotation(newDir);
    }
    public void SetTarGet(Transform newTarget) => target = newTarget;

    public Transform GetTarget() => target;
}
