using System;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float power = 1f;
    public float speed = 1f;

    float originY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 物件的原始座標 記錄在 originY 變數
        originY = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        //算出新的 Y 座標
        //基於原始 Y 座標加上 Sin 波座標 用 speed & power 分別控制速度與擺幅
        float newYPos = originY + Mathf.Sin(Time.time * speed) * power;

        // 把當前的 物件座標 暫存在 pos 變數上
        Vector3 pos = transform.position;

        // 改變 pos 變數的 y 值為新計算 newYPos
        pos.y = newYPos;

        // 重新把 newYPos 賦予 物件的 transform
        transform.position = pos;
    }
}
