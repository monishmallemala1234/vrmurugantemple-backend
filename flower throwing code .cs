using UnityEngine;
using UnityEngine.InputSystem;

public class PetalThrower : MonoBehaviour
{
    public GameObject petalPrefab;
    public Transform spawnPoint;
    public float throwForce = 3f;

    private PetalInputActions inputActions;

    private void Awake()
    {
        inputActions = new PetalInputActions();
        inputActions.Gameplay.ThrowPetal.performed += ctx => ThrowPetal();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void ThrowPetal()
    {
        GameObject petal = Instantiate(petalPrefab, spawnPoint.position, spawnPoint.rotation);
        Rigidbody rb = petal.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(spawnPoint.forward * throwForce, ForceMode.Impulse);
        }
    }
}