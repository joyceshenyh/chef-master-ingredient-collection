using UnityEngine;

public class FireMonsterSpell : MonoBehaviour
{
    // fire ring spell prefab
    private GameObject FireRingPrefab;
    
    // player
    private GameObject player;
    
    // fire time of spell, a spell is fired every fixed interval
    // if the player is within attack range of this fire monster
    private float lastFireTime;

    // the fixed interval for firing
    private float fireInterval;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // load data
        FireRingPrefab = Resources.Load<GameObject>("FireRingPrefab");
        player = GameObject.FindWithTag("Player");
        
        // initialize fire time and interval
        lastFireTime = Time.time;
        fireInterval = 5;
    }

    // Update is called once per frame
    void Update()
    {
        // what is our distance to the player?
        var distanceToPlayer = Vector3.Distance(player.transform.position, this.transform.position);
        
        // we are close enough, try fire
        if (distanceToPlayer < 10)
        {
            //Debug.Log($"close to fire monster, try fire");
            TryFire();
        }
    }

    // private helper function for firing the fire ring spell
    private void TryFire()
    {
        if (Time.time > lastFireTime + fireInterval)
        {
            //Debug.Log($"spawned fire ring spell at {lastFireTime}");
            
            var position = new Vector3(transform.position.x, transform.position.y, -1.3f);
            Instantiate(FireRingPrefab, position, Quaternion.identity);
            
            lastFireTime = Time.time;
        }
    }
}
