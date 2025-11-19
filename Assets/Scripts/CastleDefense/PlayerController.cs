using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField] CharacterData baseData;
    Spawner spawner;

    [Header("Stats")]
    float range;
    public float damage { get; private set; }
    float attackSpeed;
    int health;

    [Header("Attack")]
    [SerializeField] float arrowSpeed = 5f;
    [SerializeField] GameObject arrow; 
    float attackTimer;


    void Awake() {
        range = baseData.range;
        damage = baseData.damage;
        attackSpeed = baseData.attackSpeed;
        health = baseData.health;
    }

    void Start() {
        spawner = FindFirstObjectByType<Spawner>();
    }

    void Update() {
        if (attackTimer < 1/attackSpeed) attackTimer += Time.deltaTime;
        else {
            Attack();
            attackTimer = 0;
        }
    }

    void Attack() {
        if (spawner.spawnedEnemies.Count == 0) return;

        if (spawner.spawnedEnemies.Count == 1) {
            if (Vector2.Distance(spawner.spawnedEnemies[0].transform.position, gameObject.transform.position) < range) {
                Shoot(spawner.spawnedEnemies[0]);
            }
        }

        if (spawner.spawnedEnemies.Count > 1) {
            float closestDistance = Mathf.Infinity;
            GameObject closestTarget = spawner.spawnedEnemies[0];

            for (int i = 0; i < spawner.spawnedEnemies.Count; i++) {
                float currentDistance = Vector2.Distance(spawner.spawnedEnemies[i].transform.position, gameObject.transform.position);
                if (currentDistance < closestDistance) {
                    closestDistance = currentDistance;
                    closestTarget = spawner.spawnedEnemies[i];
                }
            }

            Shoot(closestTarget);
        }
    }

    void Shoot(GameObject enemy) {
        if (Vector2.Distance(enemy.transform.position, transform.position) < range) {
            var newArrow = Instantiate(arrow, transform.position, Quaternion.identity);
            Vector2 direction = enemy.transform.position - transform.position;
            newArrow.transform.up = direction;
            newArrow.GetComponent<Rigidbody2D>().linearVelocity = direction * arrowSpeed;
            Destroy(newArrow, 5f);
        }
    }

    public void TakeDamage(float amount) {
        health -= Mathf.FloorToInt(amount);
        if (health < 0) {
            Debug.Log("Game Over");
        }
    }

    #region Upgrades
    public void UpgradeAttackSpeed() {
        attackSpeed *= 1.15f;
    }
    public void UpgradeDamage() {
        damage *= 1.15f;
    }
    public void UpgradeRange() {
        range *= 1.15f;
    }
    public void UpgradeHealth() {
        health += 50;
    }
    #endregion
}
