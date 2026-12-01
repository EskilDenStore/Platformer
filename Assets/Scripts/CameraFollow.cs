using System.Drawing;
using System.Security.Cryptography;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Rigidbody2D player;
    [SerializeField] float maxSpeed;
    [SerializeField] float easing;
    [SerializeField] float size;
    [SerializeField] Camera camera;
    [SerializeField] Object background;
    Vector2 vel;
    Quaternion targetRotation;
    float pushSpeed = 2f;
    float time = 100f;

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        //Calculates velocity and position
        //Changes "vel" by player velocity and attempts to push the velocity to be infront of the player
        vel += (new Vector2(player.linearVelocityX/2f, player.linearVelocityY/4f) - vel) * Time.deltaTime * pushSpeed;
        //Calculate more velocity stuff and like smooth velocity idk
        Vector2 pos = Vector2.ClampMagnitude(Vector2.Lerp(transform.position, player.position + vel, easing * Time.deltaTime) - (Vector2)transform.position, maxSpeed);
        //Idk
        transform.position += (Vector3)pos;
        
        //Calculates camera tilt
        //Changes size of camera based on how far away the camera is from player
        camera.orthographicSize = math.lerp(camera.orthographicSize, distance/3f + size, easing * Time.deltaTime);
        //Rotation
        targetRotation = Quaternion.Euler(0,0,(camera.orthographicSize - size) * -math.sign(player.position.x - transform.position.x) / 1.5f);
        //Smooth rotation
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, easing * Time.deltaTime);

        background.GetComponent<Transform>().localScale = new Vector3(camera.orthographicSize, camera.orthographicSize) * 4f;
        background.GetComponent<Transform>().rotation = Quaternion.Inverse(transform.rotation);
        time += Time.deltaTime * math.pow(math.max(1,camera.orthographicSize / 10f), 2);
        background.GetComponent<SpriteRenderer>().material.SetFloat("_Clock", time);
    }
}