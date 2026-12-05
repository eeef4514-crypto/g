using UnityEngine;

namespace ProjectORBIT
{
    /// <summary>
    /// Prototype controller for the two-orb movement at the heart of Project ORBIT.
    /// Assign two Sphere objects in the Inspector, then press Play.
    /// </summary>
    public class OrbitPairController : MonoBehaviour
    {
        [Header("Orb References")]
        [SerializeField] private Transform redSphere;
        [SerializeField] private Transform blueSphere;

        [Header("Orbit Settings")]
        [SerializeField, Min(0.1f)] private float orbitRadius = 1.5f;
        [SerializeField] private float orbitSpeedDegrees = 90f;
        [SerializeField] private float heightOffset = 0f;

        [Header("Preview")]
        [SerializeField] private bool drawOrbitGizmos = true;

        private float orbitAngle;

        private void Update()
        {
            if (redSphere == null || blueSphere == null)
                return;

            orbitAngle = Mathf.Repeat(
                orbitAngle + orbitSpeedDegrees * Time.deltaTime,
                360f
            );

            float radians = orbitAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                Mathf.Cos(radians) * orbitRadius,
                heightOffset,
                Mathf.Sin(radians) * orbitRadius
            );

            Vector3 center = transform.position;
            redSphere.position = center + offset;
            blueSphere.position = center - offset;
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawOrbitGizmos)
                return;

            Gizmos.color = Color.gray;
            Gizmos.DrawWireSphere(transform.position, orbitRadius);
        }
    }
}
