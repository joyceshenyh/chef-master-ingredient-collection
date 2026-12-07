using System;
using UnityEngine;

public class IceMonsterMove : MonoBehaviour
{
    private float yCoordinate;
    private bool movingToRight;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        yCoordinate = transform.position.y;
        movingToRight = true;
    }

    // Update is called once per frame
    void Update()
    {
        MoveAround();
    }

    // allow the ice monster to move horizontally around the map
    void MoveAround()
    {
        if (transform.position.x > DataKeeper.maxCoord.x)
            movingToRight = false;
        else if (transform.position.x < DataKeeper.minCoord.x)
            movingToRight = true;

        if (movingToRight)
            transform.position = new Vector3(transform.position.x + 0.01f, yCoordinate, transform.position.z);
        else
            transform.position = new Vector3(transform.position.x - 0.01f, yCoordinate, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // collided with player!
        //Debug.Log("collided with player!");
        if (collision.gameObject.tag == "Player")
        {
            DataKeeper.HitByIceMonster();
            
            // play a player get hit sound
            var monsterHitSound = Resources.Load<AudioClip>("playerhit");
            Camera.main.GetComponent<AudioSource>().PlayOneShot(monsterHitSound, 5);
        }
    }
}
