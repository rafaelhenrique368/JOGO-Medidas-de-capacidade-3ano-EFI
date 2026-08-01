using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax_ : MonoBehaviour
{
    private float legth;
    private float startPos;

    private Transform cam;
   

    [SerializeField] float prallaxEffect;
    [SerializeField] bool infiniteParallax;
    void Start()
    {
        startPos = transform.position.x;
        legth= GetComponent<SpriteRenderer>().bounds.size.x;
        cam = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        float rePos = cam.transform.position.x * (1 - prallaxEffect);
        float Distance= cam. transform.position.x * prallaxEffect; 
        transform.position = new Vector3 (startPos + Distance, transform.position.y, transform.position.z);


        if(infiniteParallax)
        {
            if (rePos > startPos + legth)
            {
                startPos += legth;
            }
            else if (rePos < startPos - legth)
            {
                startPos -= legth;
            }
        }
        
    }
}
