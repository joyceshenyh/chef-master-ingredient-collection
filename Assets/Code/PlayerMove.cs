using System;
using Unity.VisualScripting;
using UnityEngine;

public enum Directions
{
    Left,
    Right,
    Up,
    Down,
}

public class PlayerMove : MonoBehaviour
{
    // setup move step size
    private Vector3 oneGridLength;
    private Vector3 oneGridHeight;
    
    // setup camera
    private Camera camera;
    
    // map boundaries
    private Vector3 maxCoord;
    private Vector3 minCoord;
    
    // sprites for walking animation
    [SerializeField] private Sprite[] WalkRightSprites;
    [SerializeField] private Sprite[] WalkLeftSprites;
    [SerializeField] private Sprite[] WalkUpSprites;
    [SerializeField] private Sprite[] WalkDownSprites;
    
    // facing/walking direction
    private Directions walkDirection;
    
    // which posture are we at right now in the current direction collection?
    private int walkPostureCount;

    void Start()
    {
        var grid = FindAnyObjectByType<Grid>();
        oneGridLength = new Vector3(grid.cellSize.x, 0, 0); // initialize move step size
        oneGridHeight = new Vector3(0, grid.cellSize.y, 0);
        camera = Camera.main; // camera
        
        // keep player's position the same as camera
        transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, -1);
        
        // -40 21 (left top corner)
        // 44 -19 (right bottom corner)
        // initialize map boundaries
        maxCoord = DataKeeper.maxCoord;
        minCoord = DataKeeper.minCoord;
        
        walkDirection =  Directions.Right;
        walkPostureCount = 0;
        
        RenderWalk(Directions.Right);
    }

    // Update is called once per frame
    void Update()
    {
        //GetPosition();
        TryMove();
    }

    private void TryMove()
    {
        bool hasMoved = false;
        if (Input.GetKeyDown(KeyCode.W))
        {
            //Debug.Log("W key pressed");
            camera.transform.position += oneGridHeight;
            hasMoved = true;
            RenderWalk(Directions.Up);
            if(camera.transform.position.y > maxCoord.y) // if this is outside map boundaries, move to the boundary
            {
                camera.transform.position =
                    new Vector3(camera.transform.position.x, maxCoord.y, camera.transform.position.z);
                hasMoved = false;
            }
            transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, -1);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            camera.transform.position -= oneGridHeight;
            hasMoved = true;
            RenderWalk(Directions.Down);
            if(camera.transform.position.y < minCoord.y) // if this is outside map boundaries, move to the boundary
            {
                camera.transform.position =
                    new Vector3(camera.transform.position.x, minCoord.y, camera.transform.position.z);
                hasMoved = false;
            }
            transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, -1);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            camera.transform.position += oneGridLength;
            hasMoved = true;
            RenderWalk(Directions.Right);
            if(camera.transform.position.x > maxCoord.x) // if this is outside map boundaries, move to the boundary
            {
                camera.transform.position =
                    new Vector3(maxCoord.x, camera.transform.position.y, camera.transform.position.z);
                hasMoved = false;
            }
            transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, -1);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            camera.transform.position -= oneGridLength;
            hasMoved = true;
            RenderWalk(Directions.Left);
            if(camera.transform.position.x < minCoord.x) // if this is outside map boundaries, move to the boundary
            {
                camera.transform.position =
                    new Vector3(minCoord.x, camera.transform.position.y, camera.transform.position.z);
                hasMoved = false;
            }
            transform.position = new Vector3(camera.transform.position.x, camera.transform.position.y, -1);
        }
        
        if(hasMoved)
        {
            DataKeeper.Walk();
        }
    }
    
    private void GetPosition()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            Debug.Log(camera.transform.position);
            // -40 21 (left top corner)
            // 44 -19 (right bottom corner)
        }
    }

    private void RenderWalk(Directions direction)
    {
        // we are not changing direction, just go to the next posture in the current collection
        if (walkDirection == direction)
        {
            // we have a set of 6 postures, cycle through them
            walkPostureCount = (walkPostureCount + 1) % 6;
        }
        
        // we changed direction, reset the posture
        else
        {
            walkPostureCount = 0;
            walkDirection = direction;
        }

        var sprite = walkDirection switch
        {
            Directions.Left => WalkLeftSprites[walkPostureCount],
            Directions.Right => WalkRightSprites[walkPostureCount],
            Directions.Up => WalkUpSprites[walkPostureCount],
            _ => WalkDownSprites[walkPostureCount]
        };
        
        GetComponentInChildren<SpriteRenderer>().sprite = sprite;
    }
}
