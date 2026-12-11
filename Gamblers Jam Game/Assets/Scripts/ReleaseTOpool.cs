using UnityEngine;

public class ReleaseTOpool : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.RelasetoPool();
            GameEvents.RaiseOnZombiePassEvent();
        }
        else if(other.TryGetComponent(out Human human))
        {
            human.RelasetoPool();
        }
    }
}
