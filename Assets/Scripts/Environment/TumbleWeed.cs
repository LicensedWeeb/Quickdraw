using UnityEngine;

public class TumbleWeed : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform player;
    [SerializeField] private float speed;

    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        if (distance >= 1.5f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed);
        }
        else
        {
            player.position = transform.position;
            Destroy(gameObject);
        }
    }

    public void setUp(Transform passedPlayer, Transform passedTarget)
    {
        target = passedTarget;
        player = passedPlayer;
    }
}
