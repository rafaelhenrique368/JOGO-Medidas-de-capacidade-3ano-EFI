using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.Mathematics;

public enum propertyTween { Position,Size,Angle}
public class Tween : MonoBehaviour
{

   [SerializeField] propertyTween property;
   [SerializeField] Vector3 vector;
   [SerializeField] float time;
   [SerializeField] Ease ease;
    [SerializeField] bool start;

    public void Start()
    {
        if (start) Execute();
    }

    public void Execute(float x, float y,float time, Ease ease)
    {
        this.time = time;
        vector = new Vector3(x,y,transform.localPosition.z);
        this.ease= ease;

        Invoke("ApplyTwoProperties", 0.1f);

    }
    public void Execute()
    {

        Invoke("ApplyTwoProperties", 0.1f);

    }


    public void ApplyTwoProperties( )
    {
        switch (property)
        {
            case propertyTween.Position:
                
                transform.DOMove(vector,time).SetEase(ease);

            break;

            case propertyTween.Size:

                transform.DOScale(vector, time).SetEase(ease);

            break;

            case propertyTween.Angle:

                transform.DORotate(vector, time).SetEase(ease);

                break;



        }
       



    }
    public void SetTime(float val)=> time = val;
    public void SetPropertyTween(propertyTween newPropertyTween) => property = newPropertyTween;
    public void SetEase(Ease newEase) =>  ease = newEase;
    public void SetVetor(Vector3 vec) => vector = vec;

    public float GetTime()=> time;
    public propertyTween GetPropertyTween() => property;
    public Ease GetEase() => ease;




}
