using UnityEngine;

public class MyCollider : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        //Debug.Log(collision.gameObject.name);
    }

    void OnCollisionStay(Collision collision)
    {
        //Debug.Log("Stay");
    }

    void OnCollisionExit(Collision collision)
    {
        //Debug.Log("Exit");
    }
}
