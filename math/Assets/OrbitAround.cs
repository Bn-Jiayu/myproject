using UnityEngine;

public class OrbitAround : MonoBehaviour
{
    // 定義參數
    public Transform center;
    public float radius = 2;
    public float speed = 1;

    // Update is called once per frame
    void Update()
    {
        // 使用時間作為角度使用(弧度) 加上一個速度縮放
        float angle = Time.time * speed;
        
        // 半徑 * cos, sin 可以上圓座標
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // 基於 center 物件的 transform.position 計算新座標 並賦予自己
        transform.position = new Vector3(center.transform.position.x + x, center.transform.position.y, center.transform.position.z + z);
    }
}
