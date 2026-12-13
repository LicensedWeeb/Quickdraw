using System;
using UnityEngine;

public class OffScreenHandler : MonoBehaviour
{
    [SerializeField] private GameObject tumbleWeed;
    [SerializeField] private Transform destination;

    void OnTriggerEnter(Collider col)
    {
        if(col.CompareTag("Player"))
        {
            col.gameObject.GetComponent<CharacterController>().enabled = false;
            GameObject tumbleWeedClone = Instantiate(tumbleWeed);
            tumbleWeedClone.transform.position = col.gameObject.transform.position;
            tumbleWeedClone.GetComponent<TumbleWeed>().setUp(col.gameObject.transform, destination);
        }
    }
}
