using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;
[CreateAssetMenu(fileName = "PlayerStats", menuName = "Data/Player stats")]
public class PlayerList : ScriptableObject
{
    public float health;
    public float damage;
    public float speed;
    public List<PlayerStats> statsPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      //  Debug.Log("Strong player's health"+statsPlayer[2].health);
      //  Debug.Log("Strong player's speed"+statsPlayer[2].speed);
      //  Debug.Log("Strong player's damage"+statsPlayer[2].damage);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
