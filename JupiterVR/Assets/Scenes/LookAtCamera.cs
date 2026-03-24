
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform targetToLookAt;

    void Start()
    {
  
        OVRCameraRig cameraRig = FindObjectOfType<OVRCameraRig>();

        if (cameraRig != null)
        {
            targetToLookAt = cameraRig.centerEyeAnchor;
        }
       
        else if (Camera.main != null)
        {
     
            targetToLookAt = Camera.main.transform;
        }
    }

    void LateUpdate() 
    {
        
        if (targetToLookAt != null)
        {
            
            transform.LookAt(targetToLookAt);
            
            transform.Rotate(0, 180, 0);
        }
    }
}