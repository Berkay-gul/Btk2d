using Unity.VisualScripting;
using UnityEngine;

public class DragDrop : MonoBehaviour
{   
    Camera mCamera;
    bool isclicked;
    Vector3 ofset;
    
    void Start()
    {
        mCamera= Camera.main;
    }

    private void OnMouseDown()
    {
        isclicked= true;
        Vector3 mausePosition = mCamera.ScreenToWorldPoint( Input.mousePosition );
        ofset = transform.position- mausePosition;
    }
    private void OnMouseDrag()
    {
        if (isclicked) 
        {
            Vector3 mausePosition = mCamera.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mausePosition + ofset;

        }
    }
    private void OnMouseUp()
    {
        isclicked = false;
    }

}
