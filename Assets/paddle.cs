using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 10f;
    public string inputAxis = "Vertical";

    void Update()
{
    float move = Input.GetAxis(inputAxis);
    Vector3 newPosition = transform.position + Vector3.up * move * speed * Time.deltaTime;

    
    
    transform.position = newPosition;
}}
