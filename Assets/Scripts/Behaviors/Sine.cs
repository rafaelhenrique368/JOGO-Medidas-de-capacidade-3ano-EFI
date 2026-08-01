using UnityEngine;
public enum typeSine { Horizontal, Vertical, Widh, Height, Size, Angle, }
public class Sine : MonoBehaviour
{
    [SerializeField] typeSine moviment;
    [SerializeField] float magnitude = 1f;
    [SerializeField] float period = 1f;

    private float time = 0f;

    void Update()
    {


        if (moviment == typeSine.Horizontal)
        {
            Horizontal();
        }
        else if (moviment == typeSine.Vertical)
        {
            Vertical();
        }
        else if (moviment == typeSine.Widh)
        {
            Width();
        }
        else if (moviment == typeSine.Height)
        {
            Height();
        }
        else if (moviment == typeSine.Size)
        {
            Size();
        }
        else if (moviment == typeSine.Angle)
        {
           Angle();
        }

    }

    void Horizontal()
    {
        Move(new Vector3(GetSineEquation(), transform.position.y, transform.position.z));
    }
    void Vertical()
    {
        Move(new Vector3(transform.position.x, GetSineEquation(), transform.position.z));
    }
    void Height()
    {
        Scale(new Vector3(transform.localScale.x, GetSineEquation(), transform.localScale.z));
    }
    void Width()
    {
        Scale(new Vector3(GetSineEquation(), transform.localScale.y, transform.localScale.z));
    }
    void Size()
    {
        Scale(new Vector3(GetSineEquation(), GetSineEquation(), GetSineEquation()));
    }
    void Angle()
    {
        Rotate(GetSineEquation());
    }

    void Move(Vector3 dir)
    {
        transform.position = dir;
    }
    void Scale(Vector3 scale)
    {
        transform.localScale = scale;
    }
   void Rotate(float angle)
    {
        transform.Rotate(0,0, angle);
    }
    float GetSineEquation()
    {
        time += Time.deltaTime;
        float pos = magnitude * Mathf.Sin(2 * Mathf.PI * period * time);
        return pos;
    }
    public void SetMagnitude(float val) => magnitude = val;
    public void Setperiod(float val) => period = val;
    public void SetTypeMoviment(typeSine typemoviment) => moviment = typemoviment;

    public float GetMagnitude() => magnitude;
    public typeSine GetTypeSine() => moviment;
    public float GetPeriod() => period;
    public float GetTime() => time;


}
