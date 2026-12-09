using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Transform GunMovingPart;
    [SerializeField] private LayerMask WorldLayer;
    private Vector3 target;


    void LateUpdate()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Ray ray = camera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, WorldLayer))
        {
            if (hit.collider != null)
            {
                target = hit.point;
                GunMovingPart.LookAt(target);
            }
        }
    }
}
