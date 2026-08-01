using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Frames : MonoBehaviour
{
    [SerializeField] string name_;
    [SerializeField] Sprite[] sprites;
    [SerializeField] int frame=0;
    [SerializeField] float time;
    [SerializeField] bool ExecuteStart;
    [SerializeField] bool loop;

    public void Start()
    {
        if (ExecuteStart)
        {
            ExecuteAnimation();
        }
    }
    public void SetFrameSpriteRender(int frameNumber)
    {
        GetComponent<SpriteRenderer>().sprite = sprites[frameNumber];
        frame = frameNumber;
    }
    public void SetFrameImage(int frameNumber)
    {
        GetComponent<Image>().sprite = sprites[frameNumber];
        frame = frameNumber;
    }
    public void SetTime(float val)
    {
        time = val;
    }
    public void PlayAnimation()
    {
        frame = 0;
        ExecuteAnimation();
        

    }
    public void StopAnimation()
    {
        CancelInvoke("ExecuteAnimation");
    }
    void ExecuteAnimation() 
    {
        
        if (this.enabled)
        {
            if (frame < sprites.Length)
            {
              
                SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
                spriteRenderer.sprite = sprites[frame];
                frame++;
                Invoke("ExecuteAnimation", time);
            }
            else if (frame >= sprites.Length && loop)
            {
                frame = 0;
                Invoke("ExecuteAnimation", time);
            }
        }
        
     

    }
    public Sprite GetFrame(int frameNumber) => sprites[frameNumber];
    public int GetCurrentFrame() => frame;
    public string GetName() => name_;
    public float GetTime() => time;

}
