using System;

using System.Collections;

using UnityEngine;

using UnityEngine.InputSystem;



public class PlayerShoot : MonoBehaviour

{

[SerializeField] private float minFireRate = 0.5f;

[SerializeField] private float maxFireRate = 0.1f;

[SerializeField] private float FireRateIncreaseRate = 0.01f;

[SerializeField] private float FireRateRestoreRate = 0.05f;

private float currentFireRate;



[SerializeField] private float damage = 20;



[SerializeField] private TrailRenderer trailPrefab;

[SerializeField] private float trailSpeed = 200f;



[SerializeField] private Transform GunPoint;

[SerializeField] private float bulletRange = 200f;



[SerializeField] private float getStunTime = 2f;

[SerializeField] private float remainStunTime = 5f;



private bool canShoot = true;



void Start()

{

currentFireRate = minFireRate;

}



void Update()

{

if (Mouse.current.leftButton.isPressed || Keyboard.current.spaceKey.isPressed)

{

if (canShoot)

{

StartCoroutine(Shoot());

}

}

else

{

currentFireRate = Mathf.Clamp(currentFireRate + FireRateRestoreRate * Time.deltaTime, maxFireRate, minFireRate);

}

}



IEnumerator Shoot()

{

canShoot = false;

yield return new WaitForSeconds(currentFireRate);

currentFireRate = Mathf.Clamp(currentFireRate - FireRateIncreaseRate * Time.deltaTime, maxFireRate, minFireRate);

canShoot = true;



Vector3 targetPoint = Vector3.zero;



if (Physics.Raycast(GunPoint.position, GunPoint.forward, out RaycastHit hit , bulletRange))

{

targetPoint = hit.point;

if (hit.collider.TryGetComponent(out IAttackable enemy))

{

enemy.Hit(damage);

}

}

else

{

targetPoint = GunPoint.position + (GunPoint.forward * bulletRange);

}



TrailRenderer trail = Instantiate(trailPrefab, GunPoint.position, Quaternion.identity);

StartCoroutine(SpawnTrail(trail, targetPoint));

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