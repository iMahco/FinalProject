using UnityEngine;



public class MoveForward : MonoBehaviour
{
    // set food launch speed
    public float speed = 40.0f;
    public FacingDirection directionToGo;
    public bool isSaved = false;
    public bool isProjectile = false;
    public FenceZone fenceZone;
    public bool isRunning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        // check if projectile
        if(isProjectile)
        {
            // check which direction
            switch(directionToGo)
            {
                // up
                case FacingDirection.North:
                    transform.Translate(Vector3.up * speed * Time.deltaTime);
                    break;

                // down
                case FacingDirection.South:
                    transform.Translate(Vector3.down * speed * Time.deltaTime);
                    break;

                // right
                case FacingDirection.East:
                    transform.Translate(Vector3.down * speed * Time.deltaTime);
                    break;

                // left
                case FacingDirection.West:
                    transform.Translate(Vector3.up * speed * Time.deltaTime);
                    break;
            }

            // dont check anything else, finish.
            return;
        }

        // check if saved
        if (!isSaved)
        {
            MoveIt();
        }
        else
        {

            MoveIt();
            PlayPenIt();

        }
    }

    // save what direction this object should go.
    public void SetDirection(FacingDirection dir)
    {
        directionToGo = dir;
    }

    public FacingDirection GetDirection()
    {
        return directionToGo;
    }

    public void MoveIt()
    {

        if(gameObject.CompareTag("Catcher"))
        {
            if(!isRunning)
            {
                //Debug.Log("Test");
                Animator anim = GetComponent<Animator>();
                anim.SetTrigger("Run");
                isRunning = true;
            }
        }

        // check which direction
        switch(directionToGo)
        {
            // up
            case FacingDirection.North:
                transform.Translate(Vector3.forward * speed * Time.deltaTime);
                break;

            // down
            case FacingDirection.South:
                transform.Translate(Vector3.back * speed * Time.deltaTime);
                break;

            // right
            case FacingDirection.East:
                transform.Translate(Vector3.right * speed * Time.deltaTime);
                break;

            // left
            case FacingDirection.West:
                transform.Translate(Vector3.left * speed * Time.deltaTime);
                break;
        }

        
    }

    public void PlayPenIt()
    {
        // Bounce logic
        Vector3 pos = transform.position;

        if (pos.x < fenceZone.minX)
        {
            pos.x = fenceZone.minX;
            directionToGo = FacingDirection.East;
        }
        else if (pos.x > fenceZone.maxX)
        {
            pos.x = fenceZone.maxX;
            directionToGo = FacingDirection.West;
        }

        if (pos.z < fenceZone.minZ)
        {
            pos.z = fenceZone.minZ;
            directionToGo = FacingDirection.North;
        }
        else if (pos.z > fenceZone.maxZ)
        {
            pos.z = fenceZone.maxZ;
            directionToGo = FacingDirection.South;
        }

        transform.position = pos;
    }

}
