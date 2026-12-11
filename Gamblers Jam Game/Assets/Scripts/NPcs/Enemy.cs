using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour, IAttackable
{

    [SerializeField] private float speed = 3f;
    [SerializeField] private float Maxhealth = 100f;
    [SerializeField] private float health = 100f;
    [SerializeField] private int score = 200;


    [SerializeField] private ParticleSystem DieParticle;



    private IObjectPool<GameObject> pool;

    public void Spawn(Vector3 pos, Quaternion rotation, IObjectPool<GameObject> pool)
    {
        this.pool = pool;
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
        Debug.Log("event");
        Instantiate(DieParticle, transform.position, Quaternion.identity);
        if (pool != null)
        {
            pool.Release(gameObject);

        }

        health = Maxhealth;

    }


    public void RelasetoPool()
    {
        if (pool != null)
        {
            pool.Release(gameObject);
        }
    }




}
