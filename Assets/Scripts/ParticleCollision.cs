using UnityEngine;
using System.Collections.Generic;   // <-- YOU NEED THIS

public class ParticleCollisionHandler : MonoBehaviour
{
    public ParticleSystem splashEffect;

    private List<ParticleCollisionEvent> collisionEvents;

    void Start()
    {
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    void OnParticleCollision(GameObject other)
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        int numEvents = ps.GetCollisionEvents(other, collisionEvents);

        for (int i = 0; i < numEvents; i++)
        {
            Vector3 hitPos = collisionEvents[i].intersection;
            Instantiate(splashEffect, hitPos, Quaternion.identity);
        }
    }
}
