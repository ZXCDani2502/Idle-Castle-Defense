using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class TopDownController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float bulletSpeed = 15f;

    [SerializeField] InputActionReference moveAction;
    [SerializeField] GameObject bullet;
    GameObject muzzle;

    Vector3 mousePos;
    Rigidbody2D rb;
    
    void Awake(){
        rb = GetComponent<Rigidbody2D>();
        muzzle = GameObject.Find("Muzzle");
    }

    void OnEnable() {
        moveAction.action.Enable();    
    }

    void OnDisable() {
        moveAction.action.Disable();
    }

    void Update() {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetKeyDown(KeyCode.Space)) {
            EventManager.Trigger("add-score");
        }
        if (Input.GetKeyDown(KeyCode.E)) {
            EventManager.Trigger("player-damage", 10);
        }
        if (Input.GetMouseButtonDown(0)) {
            Shoot();
        }

        LookAtMouse();
    }

    void Shoot() {
        var newBullet = Instantiate(bullet, muzzle.transform.position, Quaternion.identity);
        Vector2 direction = mousePos - transform.position;
        newBullet.transform.up = direction;
        newBullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;
        Destroy(newBullet, 1.5f);
    }

    void LookAtMouse() {
        Vector2 direction = mousePos -transform.position;
        transform.up = direction;
    }

    void FixedUpdate() {
        rb.linearVelocity = moveAction.action.ReadValue<Vector2>().normalized * moveSpeed;
    }
}
