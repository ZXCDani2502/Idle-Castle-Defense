using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PolygonCollider2D))]
public class Enemy : MonoBehaviour {
    [SerializeField] CharacterData baseData;
    Spawner spawner;

    float range;
    float damage;
    float attackSpeed;
    float moveSpeed;
    int health;

    Rigidbody2D rb;
    GameObject player;

    void Awake() {
        range = baseData.range;
        damage = baseData.damage;
        attackSpeed = baseData.attackSpeed;
        moveSpeed = baseData.moveSpeed;
        health = baseData.health;

        rb = GetComponent<Rigidbody2D>(); 
    }

    void Start() {
        player = GameObject.Find("Player");
        spawner = FindFirstObjectByType<Spawner>();
    }

    void FixedUpdate() {
        Vector2 direction = player.transform.position - transform.position;
        transform.up = direction;
        rb.linearVelocity = direction.normalized * moveSpeed;
    }

    public void TakeDamage(float amount) {
        health -= Mathf.FloorToInt(amount);
        if (health <= 0) {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D coll) {
        if (coll.gameObject.tag == "Player") {
            player.GetComponent<PlayerController>().TakeDamage(damage);
            Destroy(gameObject);
        }
        if (coll.gameObject.tag == "Bullet") {
            TakeDamage(player.GetComponent<PlayerController>().damage);
            Destroy(coll.gameObject);
        }
    }

    void OnDestroy() {
        spawner.spawnedEnemies.Remove(gameObject);
    }
}
