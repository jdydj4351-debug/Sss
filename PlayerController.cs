using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        float move = Input.GetAxis("Horizontal"); // يمين/يسار
        transform.Translate(Vector3.right * move * speed * Time.deltaTime);

        // تمنع السمكة من الخروج من الشاشة
        float clampedX = Mathf.Clamp(transform.position.x, -7.5f, 7.5f);
        transform.position = new Vector3(clampedX, transform.position.y, 0);
    }
}