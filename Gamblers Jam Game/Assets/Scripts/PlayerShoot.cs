using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SmoothShakeFree;
using Unity.VisualScripting;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private float minFireRate = 0.5f;
    [SerializeField] private float maxFireRate = 0.1f;
    [SerializeField] private float FireRateIncreaseRate = 0.01f;
    [SerializeField] private float FireRateRestoreRate = 0.05f;
    private float currentFireRate;

    [SerializeField] private float minSpread = 0f;
    [SerializeField] private float maxSpread = 0.05f;
    [SerializeField] private float spreadIncreaseRate = 0.005f;
    [SerializeField] private float spreadRestoreRate = 0.02f;
    private float currentSpread;

    [SerializeField] private float damage = 20;

    [SerializeField] private TrailRenderer trailPrefab;
    [SerializeField] private float trailSpeed = 200f;

    [SerializeField] private Transform GunPoint;
    [SerializeField] private float bulletRange = 200f;

    [SerializeField] private float getStunTime = 2f;
    [SerializeField] private float remainStunTime = 5f;
    [SerializeField] private float StunRestoreRate = 2f;
    [SerializeField] private Slider HeatSlider;

    [Header("Gun Nozzle Rotation & Heat Glow")]
    [SerializeField] private Transform gunNozzle;
    [SerializeField] private Vector3 rotateAxis = Vector3.forward;
    [SerializeField] private float minRotateSpeed = 100f;
    [SerializeField] private float maxRotateSpeed = 1200f;

    [SerializeField] private Renderer nozzleRenderer;
    [SerializeField] private Color emissionColor = Color.red;
    [SerializeField] private float minEmissionIntensity = 0f;
    [SerializeField] private float maxEmissionIntensity = 4f;
    private Material nozzleMaterial;

    private float currentStunTime = 0f;
    private bool isStunned = false;
    private bool canShoot = true;
    [SerializeField] private SmoothShake smoothShakeFree;


    [SerializeField] private AudioClip[] shootSound;
    [SerializeField] private float shootVolume = 1f;
    [SerializeField] private float shootPitch = 1f;

    [SerializeField] private AudioClip[] HeatSound;
    [SerializeField] private float HeatVolume = 1f;
    [SerializeField] private float HeatPitch = 1f;

    [SerializeField] private AudioClip[] coldSound;
    [SerializeField] private float coldVolume = 1f;
    [SerializeField] private float coldPitch = 1f;


    [SerializeField] private  ParticleSystem muzzelflash;
    [SerializeField] private  ParticleSystem hitparticle;

    void Start()
    {
        currentFireRate = minFireRate;
        currentSpread = minSpread;

        HeatSlider.minValue = 0f;
        HeatSlider.maxValue = getStunTime;
        HeatSlider.value = 0f;

        if (nozzleRenderer != null)
        {
            nozzleMaterial = nozzleRenderer.material;
            nozzleMaterial.EnableKeyword("_EMISSION");
            UpdateNozzleEmission(0f);
        }
    }

    void Update()
    {
        if (isStunned)
        {
            return;
        }

        if (Mouse.current.leftButton.isPressed || Keyboard.current.spaceKey.isPressed)
        {
            if (canShoot)
            {
                StartCoroutine(Shoot());
            }


            float fireRatePercent = Mathf.InverseLerp(minFireRate, maxFireRate, currentFireRate);
            float currentRotateSpeed = Mathf.Lerp(minRotateSpeed, maxRotateSpeed, fireRatePercent);
            gunNozzle.Rotate(rotateAxis * currentRotateSpeed * Time.deltaTime, Space.Self);


            if (currentFireRate <= maxFireRate)
            {
                currentStunTime += Time.deltaTime;

                if (currentStunTime >= getStunTime)
                {
                    StartCoroutine(Stun());
                }
            }
        }
        else
        {
            currentFireRate = Mathf.Clamp(currentFireRate + FireRateRestoreRate * Time.deltaTime, maxFireRate, minFireRate);
            currentSpread = Mathf.Clamp(currentSpread - spreadRestoreRate * Time.deltaTime, minSpread, maxSpread);
            currentStunTime = Mathf.Clamp(currentStunTime - Time.deltaTime * StunRestoreRate, 0f, getStunTime);
        }

        HeatSlider.value = currentStunTime;
        UpdateNozzleEmission(currentStunTime / getStunTime);
    }

    private void UpdateNozzleEmission(float heatPercent)
    {
        float intensity = Mathf.Lerp(minEmissionIntensity, maxEmissionIntensity, Mathf.Clamp01(heatPercent));
        nozzleMaterial.SetColor("_EmissionColor", emissionColor * intensity);
    }

    IEnumerator Stun()
    {
        isStunned = true;
        float timer = remainStunTime;

        
        SoundManager.instance.PlaySound(HeatSound ,  transform.position , HeatVolume  ,  HeatPitch );

        while (timer > 0)
        {
            timer -= Time.deltaTime;

            float heatPercent = timer / remainStunTime;
            HeatSlider.value = heatPercent * getStunTime;
            UpdateNozzleEmission(heatPercent);

            yield return null;
        }

        currentStunTime = 0f;
        currentFireRate = minFireRate;
        currentSpread = minSpread;

        HeatSlider.value = 0f;
        UpdateNozzleEmission(0f);

        
    SoundManager.instance.PlaySound(coldSound ,  transform.position , coldVolume  ,  coldPitch );

        isStunned = false;
    }

    IEnumerator Shoot()
    {
        canShoot = false;
        currentFireRate = Mathf.Clamp(currentFireRate - FireRateIncreaseRate * Time.deltaTime, maxFireRate, minFireRate);
        currentSpread = Mathf.Clamp(currentSpread + spreadIncreaseRate, minSpread, maxSpread);

        Vector3 shootDirection = GunPoint.forward;
        shootDirection += GunPoint.right * UnityEngine.Random.Range(-currentSpread, currentSpread);
        shootDirection += GunPoint.up * UnityEngine.Random.Range(-currentSpread, currentSpread);
        shootDirection.Normalize();

        Vector3 targetPoint = Vector3.zero;

        if (Physics.Raycast(GunPoint.position, shootDirection, out RaycastHit hit, bulletRange))
        {
            targetPoint = hit.point;
            if (hit.collider.TryGetComponent(out IAttackable enemy))
            {
                if (enemy != null)
                {
                enemy.Hit(damage);
                    
                }
            }

            Instantiate(hitparticle, hit.point , Quaternion.identity);
        }
        else
        {
            targetPoint = GunPoint.position + (shootDirection * bulletRange);
        }

        muzzelflash.Play();

        TrailRenderer trail = Instantiate(trailPrefab, GunPoint.position, Quaternion.identity);
        StartCoroutine(SpawnTrail(trail, targetPoint));

        smoothShakeFree.StartShake();

        if (SoundManager.instance != null)
        {
            
        SoundManager.instance.PlaySound(shootSound ,  transform.position ,  shootVolume , shootPitch);
        }

        yield return new WaitForSeconds(currentFireRate);
        canShoot = true;
    }

    private IEnumerator SpawnTrail(TrailRenderer trail, Vector3 hitPoint)
    {
        Vector3 startPosition = trail.transform.position;
        float distance = Vector3.Distance(startPosition, hitPoint);
        float remainingDistance = distance;

        while (remainingDistance > 0)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hitPoint, 1 - (remainingDistance / distance));
            remainingDistance -= trailSpeed * Time.deltaTime;
            yield return null;
        }

        trail.transform.position = hitPoint;

        Destroy(trail.gameObject, trail.time);
    }
}