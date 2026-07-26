using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BallTrajectoryHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ProjectionManager projectionManager;
    [SerializeField] private Transform spawnPoint; // usually the ball's position or hand direction
    [SerializeField] private float force = 20f;
    [SerializeField] private float arcAmount = 0.5f;

    private XRGrabInteractable grabInteractable;
    private bool isHeld = false;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void Update()
    {
        if (isHeld && projectionManager != null)
        {
            // Continuously update trajectory preview while holding
            projectionManager.SimulateTrajectory(GetComponent<BiodiversityUnitManager>(), spawnPoint, force, arcAmount);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        isHeld = true;

        if (projectionManager != null)
            projectionManager.ClearLine(); // Reset before showing
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isHeld = false;

        if (projectionManager != null)
            projectionManager.ClearLine(); // Hide line when released
    }
}
