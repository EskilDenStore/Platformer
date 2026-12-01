using System;
using Unity.Mathematics;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }
    void Update()
    {
        transform.rotation = Quaternion.Euler(0,0,Time.time * 64f);
        transform.position = startPos + new Vector3(0,math.sin(Time.time * 1.5f) / 4f,0);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<LevelManager>().LoadNextLevel();
        }
    }
}