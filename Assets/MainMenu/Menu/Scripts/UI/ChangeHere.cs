using UnityEngine;

namespace MenuKit
{
    /// <summary>
    /// "You can change this here" mark. It does nothing in the game: it highlights the object in the Hierarchy
    /// and shows it in the "Main Menu ▸ What can be changed" window.
    /// </summary>
    public class ChangeHere : MonoBehaviour
    {
        public string title;
        [TextArea(2, 6)] public string howTo;
        [Tooltip("The component that holds what you change. / Компонент, в котором лежит то, что меняют.")]
        public Component target;
        [Tooltip("Which fields of that component to show. / Какие поля этого компонента показывать.")]
        public string[] fields;
    }
}
