using System;
using Unity.Mathematics;
using UnityEngine;

public class StatManager : MonoBehaviour, IDamageable {
    [Header("Health")]
    [SerializeField] public int maxHealth = 100;
    public int CurrentHealth { get => currentHealth; private set => currentHealth = value; }
    [SerializeField] private int currentHealth;

    [Tooltip("Time in seconds the player will be invincible after getting hurt")]
    [SerializeField]
    public float iFrames = -1f;
    float iFramesTimer = -1f;

    void OnEnable() {
        EventManager.SubscribeInteger("player-damage", Damage);
        EventManager.SubscribeInteger("player-heal", Heal);
        EventManager.Subscribe("player-death", Death);
    }

    void OnDisable() {
        EventManager.UnsubscribeInteger("player-damage", Damage);
        EventManager.UnsubscribeInteger("player-heal", Heal);
        EventManager.Unsubscribe("player-death", Death);
    }

    void Awake() {
        currentHealth = maxHealth;
    }

    void Update() {
        if (iFramesTimer > 0)
            iFramesTimer -= Time.deltaTime;
    }

    public void Damage(int _amount) {
        if (iFramesTimer < 0) {
            if (currentHealth - _amount > 0) {
                currentHealth -= _amount;
                EventManager.Trigger("health-changed", currentHealth);
                
                iFramesTimer = iFrames;

            } else {
                currentHealth = 0;
                EventManager.Trigger("health-changed", currentHealth);
                EventManager.Trigger("player-death");
            }
        }
    }

    public void Heal(int _amount) {
        currentHealth = math.clamp(currentHealth + _amount, 0, maxHealth);
        EventManager.Trigger("health-changed", currentHealth);
    }

    private void Death() {
        Debug.Log("dead");
    }
}
