using UnityEngine;

public class AreaParallax : MonoBehaviour
{
    private Vector3 startPos;
    private GameObject cam;
    
    public Vector2 parallaxEffect; 
    public bool isInsideZone = false;

    void Start()
    {
        if (cam == null) cam = Camera.main.gameObject;
        startPos = transform.position;
    }

    // We use Update or FixedUpdate, but only if the player is in the zone
    void FixedUpdate()
    {
        if (isInsideZone)
        {
            // We calculate the offset based on how far the camera has moved 
            // relative to where it was when we ENTERED the zone
            Vector3 distance = new Vector3(
                cam.transform.position.x * parallaxEffect.x,
                cam.transform.position.y * parallaxEffect.y,
                0
            );

            transform.position = new Vector3(startPos.x + distance.x, startPos.y + distance.y, transform.position.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Refresh startPos to current position to prevent "jumping"
            startPos = transform.position - new Vector3(
                cam.transform.position.x * parallaxEffect.x,
                cam.transform.position.y * parallaxEffect.y,
                0
            );
            isInsideZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInsideZone = false;
        }
    }
}