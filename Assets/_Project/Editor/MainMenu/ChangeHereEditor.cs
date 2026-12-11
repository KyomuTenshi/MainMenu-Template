using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AshenMenu.EditorTools
{
    /// <summary>Оранжевые метки в Hierarchy.</summary>
    [InitializeOnLoad]
    static class ChangeHereHierarchy
    {
        static GUIStyle style;

        static ChangeHereHierarchy() => EditorApplication.hierarchyWindowItemOnGUI += Draw;

        static void Draw(int id, Rect rect)
        {
#pragma warning disable 0618 // в Unity 6.3 метка в Hierarchy всё ещё приходит как int
            var go = EditorUtility.InstanceIDToObject(id) as GameObject;
#pragma warning restore 0618
            if (go == null || !go.TryGetComponent(out ChangeHere mark)) return;
            style ??= new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.black },
            };
            var text = new GUIContent("✎ " + mark.title, mark.howTo);
            float width = style.CalcSize(text).x + 10f;
            var tag = new Rect(rect.xMax - width, rect.y + 1f, width, rect.height - 2f);
            EditorGUI.DrawRect(tag, new Color(1f, 0.72f, 0.25f));
            GUI.Label(tag, text, style);
        }
    }

    /// <summary>Подсказка в Inspector и поля, которые обычно меняют.</summary>
    [CustomEditor(typeof(ChangeHere))]
    class ChangeHereInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            var mark = (ChangeHere)target;
            EditorGUILayout.HelpBox(mark.title.ToUpperInvariant() + "\n" + mark.howTo, MessageType.Info);
            DrawFields(mark.target, mark.fields);
            if (GUILayout.Button("Все места, которые можно менять")) ChangeHereWindow.Open();
        }

        public static void DrawFields(Component component, string[] fields)
        {
            if (component == null || fields == null) return;
            var serialized = new SerializedObject(component);
            serialized.Update();
            foreach (var name in fields)
            {
                var property = serialized.FindProperty(name);
                if (property != null) EditorGUILayout.PropertyField(property, true);
            }
            serialized.ApplyModifiedProperties();
        }
    }

    /// <summary>Одно окно со всем, что меняют чаще всего. Правит префабы, поэтому изменения видны и в меню, и в паузе.</summary>
    class ChangeHereWindow : EditorWindow
    {
        const string MenuPrefab = "Assets/_Project/UI/Menu/Prefabs/Menu.prefab";
        Vector2 scroll;

        [UnityEditor.MenuItem("Меню/Что можно изменить", priority = 0)]
        public static void Open() => GetWindow<ChangeHereWindow>("Что можно изменить").Show();

        [UnityEditor.MenuItem("Меню/Открыть сцену главного меню", priority = 20)]
        static void OpenMainMenu() => OpenScene("Assets/_Project/Scenes/MainMenu.unity");


        static void OpenScene(string path)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(path);
        }

        void OnGUI()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MenuPrefab);
            if (prefab == null)
            {
                EditorGUILayout.HelpBox("Не найден " + MenuPrefab, MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox("Меняй прямо здесь. Картинку или звук перетащи из окна Project в нужное поле.", MessageType.None);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var mark in prefab.GetComponentsInChildren<ChangeHere>(true))
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(mark.title, EditorStyles.boldLabel);
                EditorGUILayout.LabelField(mark.howTo, EditorStyles.wordWrappedMiniLabel);

                // Правим самый «внутренний» префаб (префаб экрана), чтобы не копить переопределения
                var source = mark.target != null
                    ? PrefabUtility.GetCorrespondingObjectFromOriginalSource(mark.target) ?? mark.target
                    : null;
                EditorGUI.BeginChangeCheck();
                ChangeHereInspector.DrawFields(source, mark.fields);
                if (EditorGUI.EndChangeCheck() && source != null) EditorUtility.SetDirty(source);

                if (GUILayout.Button("Показать объект", GUILayout.Width(140f))) Reveal(prefab.transform, mark.transform);
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button("Сохранить изменения")) AssetDatabase.SaveAssets();
        }

        /// <summary>Открывает Menu.prefab и выделяет в нём нужный объект.</summary>
        static void Reveal(Transform root, Transform child)
        {
            var path = new List<int>();
            for (var t = child; t != root; t = t.parent) path.Insert(0, t.GetSiblingIndex());
            AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<GameObject>(MenuPrefab));
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage == null) return;
            var found = stage.prefabContentsRoot.transform;
            foreach (int index in path) found = found.GetChild(index);
            Selection.activeGameObject = found.gameObject;
            EditorGUIUtility.PingObject(found.gameObject);
        }

        void OnLostFocus() => AssetDatabase.SaveAssets();
    }
}
