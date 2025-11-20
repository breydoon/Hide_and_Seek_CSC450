using UnityEngine;

public class PlayerCatcher : MonoBehaviour
{
    public Transform player;
    public Transform prison;
    private Vector3 savedPosition;
    void Start()
    {
        player = GameObject.Find("Player").transform;
        prison = GameObject.Find("Prison").transform;
        savedPosition = prison.position;
    }
    void OnTriggerEnter(Collider thing)
    {
        if(thing.gameObject.tag == "Player")
        {
            //player.position = savedPosition;
            Debug.Log("YOU'VE BEEN CAUGHT!");
        }
    }
}
