using UnityEngine;

public class Player : MonoBehaviour
{
    public float flyvelocity = 400f;
    private Rigidbody2D body;
    private bool isAlive = true;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isAlive) return;
        if (Input.GetMouseButtonDown(0))
        {
            body.linearVelocity = Vector2.zero;
            body.AddForce(new Vector2(0, flyvelocity));
        }
    }

    void OnCollisionEnter2D(Collision2D col)
{
    Debug.Log("Collision tag: " + col.gameObject.tag);
    if (col.gameObject.tag == "Pipe")
    {
        isAlive = false;
        GameManager.Instance.GameOver();
    }
}
}