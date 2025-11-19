using UnityEngine;

//[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Sword : MonoBehaviour {
    [SerializeField] float moveSpeed = 5f;

    Vector3 mousePos;
    Rigidbody2D rb;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        LookAtMouse();
    }

    private void LookAtMouse() {
        Vector2 direction = mousePos - transform.position;
        transform.up = direction;
    }
}
