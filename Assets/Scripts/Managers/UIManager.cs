using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour {
    [SerializeField] TextMeshProUGUI scoreText;
    int score;

    [SerializeField] Slider healthSlider;
    GameObject player;

    void OnEnable() {
        EventManager.SubscribeInteger("health-changed", UpdateHealth);
        EventManager.SubscribeInteger("coin-collected", AddScore);
        EventManager.Subscribe("add-score", AddScore);
    }


    void OnDisable() {
        EventManager.UnsubscribeInteger("health-changed", UpdateHealth);
        EventManager.UnsubscribeInteger("coin-collected", AddScore);
        EventManager.Unsubscribe("add-score", AddScore);
    }


    void Start() {
        player = GameObject.Find("Player");
        var statManager = player.GetComponent<StatManager>();
        healthSlider.maxValue = statManager.maxHealth;
        healthSlider.value = statManager.maxHealth;
    }

    void UpdateHealth(int value) {
        healthSlider.value = value;
    }

    void AddScore(int _score) {
        StartCoroutine(FadeScore(_score));
    }

    public void AddScore() {
        StartCoroutine(FadeScore(Random.Range(100, 1000)));
    }

    IEnumerator FadeScore(int points) {
        for (int i = 0; i < 100; i++) {
            score += points / 100;
            scoreText.text = score.ToString();
            yield return new WaitForSeconds(0.01f);
        }
    }
}
