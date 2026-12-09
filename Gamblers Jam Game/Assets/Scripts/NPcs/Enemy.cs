using UnityEngine;

public class Enemy : MonoBehaviour, IAttackable
{

    [SerializeField] private float speed = 3f;
    [SerializeField] private float Maxhealth = 100f;
    [SerializeField] private float health = 100f;
    [SerializeField] private int score = 200;

    private WaveSpawner spawner;

    public void Spawn(Vector3 pos, Quaternion rotation, WaveSpawner spawner)
    {
        this.spawner = spawner;
        transform.position = pos;
        transform.rotation = rotation;
        gameObject.SetActive(true);
    }

    void Update()
    {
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
        GameEvents.RaiseOnEnemyDieEvent(score);
        if (spawner != null)
        {
            spawner.enemyPool.Release(gameObject);
        }
        health = Maxhealth;

    }
}
