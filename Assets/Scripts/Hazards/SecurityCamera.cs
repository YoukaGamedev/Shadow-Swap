using UnityEngine;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Hazards
{
    public class SecurityCamera : MonoBehaviour
    {
        [SerializeField] private AlarmSystem linkedAlarm;
        [SerializeField] private Transform rotatingPart;
        [SerializeField] private float sweepAngle = 45f;
        [SerializeField] private float sweepSpeed = 30f;

        private float _baseAngle;

        private void Awake()
        {
            if (rotatingPart != null)
                _baseAngle = rotatingPart.eulerAngles.z;
        }

        private void Update()
        {
            if (rotatingPart == null)
                return;

            float angle = _baseAngle + Mathf.Sin(Time.time * sweepSpeed * Mathf.Deg2Rad) * sweepAngle;
            rotatingPart.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical != null && physical.IsAlive)
            {
                linkedAlarm?.TriggerAlarm();
                physical.Kill();
                return;
            }

            ShadowBodyController shadow = other.GetComponent<ShadowBodyController>();
            if (shadow != null)
                linkedAlarm?.TriggerAlarm();
        }
    }
}
