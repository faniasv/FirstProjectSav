using UnityEngine;

public class PlaygroundScript : MonoBehaviour
{
    public class Character
    {
        public string characterName;
        public int health;
        public void ShowInfo()
        {
            Debug.Log("Character Name: " + characterName);
            Debug.Log("Health: " + health);
        }
    }

    void Start()
    {
        Character player = new Character();
        player.characterName = "Player";
        player.health = 100;

        Character enemy = new Character();
        enemy.characterName = "Enemy";
        enemy.health = 50;

        player.ShowInfo();
        enemy.ShowInfo();
    }
}