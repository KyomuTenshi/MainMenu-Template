using UnityEngine;

namespace AshenMenu
{
    /// <summary>
    /// Метка «здесь можно менять». Сама в игре ничего не делает: подсвечивает объект в Hierarchy
    /// и показывает его в окне «Меню ▸ Что можно изменить».
    /// </summary>
    public class ChangeHere : MonoBehaviour
    {
        public string title;
        [TextArea(2, 6)] public string howTo;
        [Tooltip("Компонент, в котором лежит то, что меняют.")]
        public Component target;
        [Tooltip("Какие поля этого компонента показывать.")]
        public string[] fields;
    }
}
