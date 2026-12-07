using System;
using UnityEngine;

public class FireRingSpell : MonoBehaviour
{
    // record the time this spell is created
    private float createTime;
    
    // the survival time of this spell
    // after which it will be destroyed
    private float surviveTime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        createTime = Time.time;
        surviveTime = 5;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > createTime + surviveTime)
        {
            Destroy(this.gameObject);
        }
        
        // spell becomes larger every update
        transform.localScale +=  new Vector3(0.07f, 0.07f, 0);
    }
    
    // collision with player
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            DataKeeper.HitByFireMonster();
            
            // play the player get hit sound
            var monsterHitSound = Resources.Load<AudioClip>("playerhit");
            Camera.main.GetComponent<AudioSource>().PlayOneShot(monsterHitSound, 5);
            
            // destroy this fire ring spell
            Destroy(this.gameObject);
        }
    }
}
