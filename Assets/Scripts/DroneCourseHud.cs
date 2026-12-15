using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    public sealed class DroneCourseHud : MonoBehaviour
    {
        [SerializeField] private GateCourse _course;
        [SerializeField] private DroneAutoLevel _stabilizer;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tKey.wasPressedThisFrame)
                _stabilizer.enabled = !_stabilizer.enabled;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12f, 12f, 235f, 77f), GUIContent.none);
            string status = $"Рамки: {_course.Passed}/{_course.Total}";
            if (_course.Finished)
                status += "  Финиш";
            GUI.Label(new Rect(24f, 17f, 208f, 22f), status);
            GUI.Label(new Rect(24f, 39f, 208f, 22f), $"Время: {_course.Elapsed:0.0} с");
            string stabilization = _stabilizer.enabled ? "вкл." : "выкл.";
            GUI.Label(new Rect(24f, 61f, 208f, 22f), $"Стабилизация: {stabilization} [T]");
        }
    }
}
