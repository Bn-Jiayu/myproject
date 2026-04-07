using UnityEngine;

public class Raycasting : MonoBehaviour
{
    public LayerMask layerMask;
    public float distance = 2;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, distance, layerMask))
            {
                Debug.Log(hit.collider.name);
            }

            Debug.DrawRay(transform.position, transform.forward * distance, Color.green, 0.1f);
        }
    }
}
