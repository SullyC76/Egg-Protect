using Unity.VisualScripting;
using UnityEngine;

public class EggMovement : MonoBehaviour
{
    public GameObject Egg;
    public float speed = 5f;
    public float edge = 10f;

    // Update is called once per frame
    void Update()
    {
        Vector2 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        if(pos.x < -edge)
        {
            speed = Mathf.Abs(speed);
        }
        else if (pos.x > edge)
        {
            speed = -Mathf.Abs(speed);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Nest"))
        {
            if(Random.value < .5f)
            {
                speed *= -1f;
            }
        }
    }
}