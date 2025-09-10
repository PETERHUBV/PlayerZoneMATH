using UnityEngine;

public class PlayerMovement : MonoBehaviour

{
    public float movespeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.W)) moveY = 1f;
        if (Input.GetKey(KeyCode.S)) moveY = -1f;
        if (Input.GetKey(KeyCode.A)) moveX = -1f;
        if (Input.GetKey(KeyCode.D)) moveX = 1f;

        if (moveX != 0f || moveY != 0f)
        {
            float newX = transform.position.x + moveX * movespeed * Time.deltaTime;
            float newY = transform.position.y + moveY * movespeed * Time.deltaTime;
            float newZ = transform.position.z;

            transform.position = new UnityEngine.Vector3(newX, newY, newZ);
        }
    }
}