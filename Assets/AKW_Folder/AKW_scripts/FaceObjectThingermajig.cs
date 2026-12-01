using UnityEngine;

public class FaceObjectThingermajig : MonoBehaviour
{
    
    public GameObject FaceObject;

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(FaceObject.transform.position);
    }
}
