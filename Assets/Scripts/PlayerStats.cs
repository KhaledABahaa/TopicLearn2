using UnityEngine;


public class PlayerStats : MonoBehaviour
{
    public int health = 40;
    public float speed = 9.5f;
    public float damage = 7.5f;
    public PlayerList currentStats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      //  Debug.Log("Player's health is"+health);
      //  Debug.Log("Player's speed is"+speed);
      //  Debug.Log("Player's damage is"+damage);
       Debug.Log("Strong player's health"+ currentStats.health);
       Debug.Log("Strong player's speed"+ currentStats.speed);
       Debug.Log("Strong player's damage"+ currentStats.damage);
     
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
