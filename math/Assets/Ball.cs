using UnityEngine;

public class Ball : MonoBehaviour
{
    public ForceMode ForceMode;

    public Vector3 direction;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space press");

            GetComponent<Rigidbody>().AddForce(direction, ForceMode);


        }
    }
}
