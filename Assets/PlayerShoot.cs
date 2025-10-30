using UnityEngine;
using UnityEngine.InputSystem; // new Input System

public class PlayerShoot : MonoBehaviour
{
    public GameObject pinPrefab;
    public Transform firePoint;        // optional; if null we use player center
    public float shootCooldown = 0.15f;
    float _nextOk;

    void Update()
    {
        bool pressed = Keyboard.current.spaceKey.wasPressedThisFrame 
                       || Mouse.current.leftButton.wasPressedThisFrame; // alt "Fire1"

        if (pressed && Time.time >= _nextOk)
        {
            _nextOk = Time.time + shootCooldown;
            Vector3 spawnPos = firePoint ? firePoint.position : transform.position;
            Instantiate(pinPrefab, spawnPos, Quaternion.identity);
        }
    }
}
