
using UnityEngine;

public class DragDrop : MonoBehaviour
{

    private bool dragging = false;
    private float distance;
    private Vector3 startDist;
    private bool onDrop;

    private void Start()
    {
        gameObject.AddComponent<BoxCollider2D>();
    }

    void OnMouseDown()
    {
        distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        dragging = true;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 rayPoint = ray.GetPoint(distance);
        startDist = transform.position - rayPoint;
    }

    void OnMouseUp()
    {
        dragging = false;
        onDrop = true;
        Invoke("ResetOnDrop", 0);
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        // Mouse Input
        if (dragging)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector3 rayPoint = ray.GetPoint(distance);
            transform.position = rayPoint + startDist;
        }
#endif

#if UNITY_ANDROID || UNITY_IOS
    // Touch Input
    if (Input.touchCount > 0)
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    distance = Vector3.Distance(transform.position, Camera.main.transform.position);
                    dragging = true;
                    Vector3 rayPoint = ray.GetPoint(distance);
                    startDist = transform.position - rayPoint;
                }
            }
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            dragging = false;
            onDrop = true;
            Invoke("ResetOnDrop", 0);
        }
        else if (touch.phase == TouchPhase.Moved && dragging)
        {
            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            Vector3 rayPoint = ray.GetPoint(distance);
            transform.position = rayPoint + startDist;
        }
    }
#endif
    }

    public void ResetOnDrop()
    {
        onDrop = false;
    }

    public bool GetOnDrop() => onDrop;

}
