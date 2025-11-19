using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject {
    public float range;
    public float damage;
    public float attackSpeed;
    public float moveSpeed;
    public int health;
}
