using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MenuKit.EditorTools
{
    /// <summary>Orange marks in the Hierarchy.</summary>
    [InitializeOnLoad]
    static class ChangeHereHierarchy
    {
        static GUIStyle style;

        static ChangeHereHierarchy()
        {
            EditorApplication.hierarchyWindowItemOnGUI += Draw;
            EditorLoc.Changed += EditorApplication.RepaintHierarchyWindow;
        }

        static void Draw(int id, Rect rect)
        {
#pragma warning disable 0618 // Unity 6.3 still passes the Hierarchy item id as int
            var go = EditorUtility.InstanceIDToObject(id) as GameObject;
#pragma warning restore 0618
            if (go == null || !go.TryGetComponent(out ChangeHere mark)) return;
            style ??= new GUIStyle(EditorStyles.miniBoldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.black },
            };
            var text = new GUIContent("✎ " + EditorLoc.Mark(mark.title), EditorLoc.Mark(mark.howTo));
            float width = style.CalcSize(text).x + 10f;
            var tag = new Rect(rect.xMax - width, rect.y + 1f, width, rect.height - 2f);
            EditorGUI.DrawRect(tag, new Color(1f, 0.72f, 0.25f));
            GUI.Label(tag, text, style);
        }
    }

    /// <summary>Hint in the Inspector and the fields you usually change.</summary>
    [CustomEditor(typeof(ChangeHere))]
    class ChangeHereInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            var mark = (ChangeHere)target;
            EditorGUILayout.HelpBox(EditorLoc.Mark(mark.title).ToUpperInvariant() + "\n" + EditorLoc.Mark(mark.howTo), MessageType.Info);
            DrawFields(mark.target, mark.fields);
            if (GUILayout.Button(EditorLoc.T("All places you can change", "Все места, которые можно менять"))) ChangeHereWindow.Open();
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

    /// <summary>
    /// One window with everything you change most often. It edits the prefabs, so the changes show in both the menu and the pause menu.
    /// </summary>
    class ChangeHereWindow : EditorWindow
    {
        const string MenuPrefab = "Assets/MainMenu/Menu/Prefabs/Menu.prefab";
        Vector2 scroll;

        static string WindowTitle => EditorLoc.T("What can be changed", "Что можно изменить");

        [UnityEditor.MenuItem(EditorLoc.MenuWindow, priority = 0)]
        public static void Open() => GetWindow<ChangeHereWindow>(WindowTitle).Show();

        [UnityEditor.MenuItem(EditorLoc.MenuOpenScene, priority = 20)]
        static void OpenMainMenu() => OpenScene("Assets/MainMenu/Menu/MainMenu.unity");


        [UnityEditor.MenuItem(EditorLoc.MenuLangEnglish, priority = 60)]
        static void SetEnglish() => EditorLoc.Russian = false;

        [UnityEditor.MenuItem(EditorLoc.MenuLangEnglish, true)]
        static bool SetEnglishValidate()
        {
            UnityEditor.Menu.SetChecked(EditorLoc.MenuLangEnglish, !EditorLoc.Russian);
            return true;
        }

        [UnityEditor.MenuItem(EditorLoc.MenuLangRussian, priority = 61)]
        static void SetRussian() => EditorLoc.Russian = true;

        [UnityEditor.MenuItem(EditorLoc.MenuLangRussian, true)]
        static bool SetRussianValidate()
        {
            UnityEditor.Menu.SetChecked(EditorLoc.MenuLangRussian, EditorLoc.Russian);
            return true;
        }

        void OnEnable() => EditorLoc.Changed += Repaint;
        void OnDisable() => EditorLoc.Changed -= Repaint;

        static void OpenScene(string path)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(path);
        }

        void OnGUI()
        {
            titleContent.text = WindowTitle;
            EditorLoc.DrawSwitch();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MenuPrefab);
            if (prefab == null)
            {
                EditorGUILayout.HelpBox(EditorLoc.T("Not found: ", "Не найден ") + MenuPrefab, MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox(EditorLoc.T(
                "Change things right here. Drag an image or a sound from the Project window into the field.",
                "Меняй прямо здесь. Картинку или звук перетащи из окна Project в нужное поле."), MessageType.None);
            DrawFontSwap();
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var mark in prefab.GetComponentsInChildren<ChangeHere>(true))
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(EditorLoc.Mark(mark.title), EditorStyles.boldLabel);
                EditorGUILayout.LabelField(EditorLoc.Mark(mark.howTo), EditorStyles.wordWrappedMiniLabel);

                // Edit the innermost prefab (the screen prefab) so overrides do not pile up
                var source = mark.target != null
                    ? PrefabUtility.GetCorrespondingObjectFromOriginalSource(mark.target) ?? mark.target
                    : null;
                EditorGUI.BeginChangeCheck();
                ChangeHereInspector.DrawFields(source, mark.fields);
                if (EditorGUI.EndChangeCheck() && source != null) EditorUtility.SetDirty(source);

                if (GUILayout.Button(EditorLoc.T("Show object", "Показать объект"), GUILayout.Width(140f))) Reveal(prefab.transform, mark.transform);
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button(EditorLoc.T("Save changes", "Сохранить изменения"))) AssetDatabase.SaveAssets();
        }

        Font menuFont;

        /// <summary>One field to change the font of every menu text.</summary>
        void DrawFontSwap()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(EditorLoc.T("Font for the whole menu", "Шрифт всего меню"), EditorStyles.boldLabel);
            EditorGUILayout.LabelField(EditorLoc.T(
                "The template uses Unity's default font. Pick your own font (it must contain the letters of every language you support) and press the button.",
                "Шаблон использует стандартный шрифт Unity. Выберите свой шрифт (в нём должны быть буквы всех ваших языков) и нажмите кнопку."), EditorStyles.wordWrappedMiniLabel);
            menuFont = (Font)EditorGUILayout.ObjectField(menuFont, typeof(Font), false);
            using (new EditorGUI.DisabledScope(menuFont == null))
            {
                if (GUILayout.Button(EditorLoc.T("Apply to all menu texts", "Применить ко всем надписям меню"))) ApplyFont(menuFont);
            }
            EditorGUILayout.EndVertical();
        }

        static void ApplyFont(Font font)
        {
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/MainMenu/Menu/Prefabs" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject root = PrefabUtility.LoadPrefabContents(path);
                bool dirty = false;
                foreach (var text in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(text)) continue;   // a nested prefab is changed in its own file
                    if (text.font == font) continue;
                    text.font = font;
                    dirty = true;
                    changed++;
                }
                if (dirty) PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }
            AssetDatabase.SaveAssets();
            Debug.Log(EditorLoc.T("[Menu] Font changed on texts: ", "[Menu] Шрифт сменён у надписей: ") + changed);
        }

        /// <summary>Opens Menu.prefab and selects the object in it.</summary>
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
