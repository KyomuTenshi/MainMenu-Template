using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MenuKit
{
    /// <summary>
    /// Test scene for the pause menu. WASD / arrows / left stick move the cube; Esc / Start opens the pause menu.
    /// It also shows how a game fills the save: SaveSystem.Current.progress / details are updated every frame,
    /// so Save in the pause stores them and Load Game restores the cube position. Delete the Test folder when done.
    /// </summary>
    public class PauseTestPlayer : MonoBehaviour
    {
        public float speed = 5f;
        public float limit = 9f;
        float walked;

        void Start()
        {
            SaveSystem.EnsureSession(SceneManager.GetActiveScene().name);
            var rec = SaveSystem.Current;
            if (SaveSystem.ContinuedSession) Restore(rec);
            Write(rec);
        }

        void Update()
        {
            var move = Vector2.zero;
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
            }
            if (Gamepad.current != null) move += Gamepad.current.leftStick.ReadValue();
            move = Vector2.ClampMagnitude(move, 1f);

            var step = new Vector3(move.x, 0f, move.y) * (speed * Time.deltaTime);   // 0 while the game is paused
            var p = transform.position + step;
            p.x = Mathf.Clamp(p.x, -limit, limit);
            p.z = Mathf.Clamp(p.z, -limit, limit);
            transform.position = p;
            walked += step.magnitude;
            Write(SaveSystem.Current);
        }

        void Write(SaveRecord rec)
        {
            if (rec == null) return;
            var p = transform.position;
            rec.progress = Mathf.RoundToInt(walked) + " " + Loc.T("м");
            rec.details = "X " + p.x.ToString("F1", CultureInfo.InvariantCulture) + "  Z " + p.z.ToString("F1", CultureInfo.InvariantCulture);
        }

        void Restore(SaveRecord rec)
        {
            var m = Regex.Match(rec.details ?? "", @"X\s*(-?[\d.]+)\s+Z\s*(-?[\d.]+)");
            if (m.Success && float.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float x)
                          && float.TryParse(m.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
                transform.position = new Vector3(x, transform.position.y, z);
            var d = Regex.Match(rec.progress ?? "", @"\d+");
            if (d.Success) walked = int.Parse(d.Value);
        }

        void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            var style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 40) };
            GUI.Label(new Rect(20, 16, Screen.width - 40, 80), Loc.T("WASD / стик — движение    Esc / Start — пауза"), style);
        }
    }
}
