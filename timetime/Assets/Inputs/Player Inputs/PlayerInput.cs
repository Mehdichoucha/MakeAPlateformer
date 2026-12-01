using UnityEngine;


public class PlayerInput : MonoBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
    }
        


    public void Jump()
    {
        Debug.Log("Jump!");
        rb.AddForce(new Vector3(0, 2, 0), ForceMode.Impulse);
    }
}
