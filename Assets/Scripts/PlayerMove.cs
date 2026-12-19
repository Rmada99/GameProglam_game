using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _scalar = 0.01f;

    private void Update()
    {
        var position = transform.position;
        var rotation = transform.rotation;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            rotation.x -= _scalar;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rotation.x += _scalar;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rotation.y += _scalar;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rotation.y -= _scalar;
        }

        if (Input.GetKey(KeyCode.W))
        {
            position.z += _scalar;
        }

        if (Input.GetKey(KeyCode.S))
        {
            position.z -= _scalar;
        }

        transform.position = position;
        transform.rotation = rotation;
    }

}
