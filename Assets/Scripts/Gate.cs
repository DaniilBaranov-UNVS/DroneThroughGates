using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class Gate : MonoBehaviour
    {
        [SerializeField] private Renderer[] _frame;

        private GateCourse _course;
        private BoxCollider _opening;
        private Rigidbody _attempt;
        private Rigidbody _contactBody;
        private double _contactTime = double.NegativeInfinity;
        private bool _hitFrame;
        private bool _exitedForward;

        public int Index { get; private set; }

        public void Bind(GateCourse course, int index)
        {
            _course = course;
            Index = index;
            _opening = GetComponent<BoxCollider>();
            _opening.isTrigger = true;
        }

        public void SetColor(Color color)
        {
            foreach (Renderer part in _frame) part.material.color = color;
        }

        private void OnTriggerEnter(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (_course == null || body == null || _attempt != null)
                return;
            if (transform.InverseTransformPoint(body.worldCenterOfMass).z >= _opening.center.z ||
                Vector3.Dot(body.linearVelocity, transform.forward) <= 0f)
                return;

            _attempt = body;
            _hitFrame = _contactBody == body && Time.fixedTimeAsDouble - _contactTime <= Time.fixedDeltaTime;
        }

        private void OnTriggerExit(Collider other)
        {
            if (_attempt == null || other.attachedRigidbody != _attempt)
                return;

            Vector3 position = transform.InverseTransformPoint(_attempt.worldCenterOfMass) - _opening.center;
            Vector3 halfSize = _opening.size * 0.5f;
            _exitedForward = position.z >= halfSize.z && Mathf.Abs(position.x) <= halfSize.x &&
                Mathf.Abs(position.y) <= halfSize.y;
            if (!_exitedForward)
                _attempt = null;
        }

        private void OnCollisionEnter(Collision collision)
        {
            RecordContact(collision.rigidbody);
        }

        private void OnCollisionStay(Collision collision)
        {
            RecordContact(collision.rigidbody);
        }

        private void RecordContact(Rigidbody body)
        {
            _contactBody = body;
            _contactTime = Time.fixedTimeAsDouble;
            if (body == _attempt)
                _hitFrame = true;
        }

        private void FixedUpdate()
        {
            if (!_exitedForward)
                return;

            if (_attempt != null && !_hitFrame)
                _course.OnGateEntered(this, _attempt);

            _attempt = null;
            _exitedForward = false;
        }
    }
}
