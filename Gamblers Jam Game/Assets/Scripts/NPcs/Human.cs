using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

public class Human : MonoBehaviour, IAttackable
{
    [SerializeField] private float NormalSpeed = 5f;
    [SerializeField] private float EnemyInFrountSpeed = 3f;
    private float speed;
    [SerializeField] private float health = 100f;

    private WaveSpawner spawner;

    public void Spawn(Vector3 pos, Quaternion rotation, WaveSpawner spawner)
    {
        this.spawner = spawner;
        transform.position = pos;
        transform.rotation = rotation;
        gameObject.SetActive(true);
    }

    void Start()
    {
        speed = NormalSpeed;
    }

    void Update()
    {
        if(Physics.Raycast(transform.position , -transform.forward , out RaycastHit hit, 5f  ))
        {
            if (hit.collider.TryGetComponent(out Enemy enemy))
            {
                speed = EnemyInFrountSpeed;
            }
            else
            {
                speed = NormalSpeed;
            }
        }
        else
        {
            speed = NormalSpeed;
        }
        transform.Translate(-transform.forward * speed * Time.deltaTime);
    }

    public void Hit(float damage)
    {
        Debug.LogWarning($"Hit {name}");
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GameEvents.RaiseOnHumanDieEvent();
        spawner.humanPool.Release(this.gameObject);
    }
}
