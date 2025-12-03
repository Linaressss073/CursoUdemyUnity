using UnityEngine;

public class Dropper : MonoBehaviour
{
    [SerializeField] float timeToWait = 2f;
    MeshRenderer myMeshRenderer;
    Rigidbody myRigibBody;
    
    void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigibBody = GetComponent<Rigidbody>();

        myMeshRenderer.enabled = false;
        myRigibBody.useGravity = false;
    }

    void Update()
    {
        if (Time.time > timeToWait)
        {
            myMeshRenderer.enabled = true;
            myRigibBody.useGravity = true;
        } 
    }
}
