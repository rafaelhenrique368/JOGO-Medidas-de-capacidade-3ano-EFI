using UnityEngine;

public class Rotate : MonoBehaviour
{
    private float velocidadeAtual;
    [SerializeField] float acceleration = 10f;
    [SerializeField] Vector3 angle;

    void Update()
    {
        Rotate_(angle);

    }
    public void Rotate_(Vector3 angle)
    {
        velocidadeAtual += acceleration * Time.deltaTime;

        float rotacao = velocidadeAtual * Time.deltaTime;

        transform.Rotate(angle * rotacao);
    }

    public void SetAcceleration(float val) => acceleration = val;
    public void SetAngle( Vector3 newangle) => angle = newangle;

    public float GetAcceleration() => acceleration;
}
