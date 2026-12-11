using UnityEngine;
using UnityEngine.Pool;

public class Human : MonoBehaviour, IAttackable
{
    [SerializeField] private float NormalSpeed = 5f;
    [SerializeField] private float EnemyInFrountSpeed = 3f;
    private float speed;
    [SerializeField] private float health = 100f;


    [SerializeField] private ParticleSystem dieParticle;
    [SerializeField] private AudioClip[] diesound;
    [SerializeField] private float dieVolume = 1f;
    [SerializeField] private float diePitch = 1f;




    private IObjectPool<GameObject> pool;

    public void Spawn(Vector3 pos, Quaternion rotation, IObjectPool<GameObject> pool)
    {
        this.pool = pool;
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
        if (Physics.Raycast(transform.position, -transform.forward, out RaycastHit hit, 5f))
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
        SoundManager.instance.PlaySound(diesound, transform.position, dieVolume, diePitch);
        Debug.Log("sound");
        if (dieParticle != null)
        {
            Instantiate(dieParticle, transform.position, Quaternion.identity);
            Debug.Log("particle");
        }

        GameEvents.RaiseOnHumanDieEvent();
        Debug.Log("event");
        if (pool != null)
            pool.Release(this.gameObject);
        Debug.Log("pool");
    }


    public void RelasetoPool()
    {
        if (pool != null)
        {
            pool.Release(gameObject);
        }
    }



}
