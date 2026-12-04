using UnityEditor;
using UnityEngine;

namespace MyTools.Editor.UI
{
    /// <summary>
    /// GameObject > UI (also the Hierarchy's right-click menu) entries that drop a copy of one of
    /// MyTools' template prefabs (Editor/Templates) under the selected object, unpacked so it's
    /// plain objects to edit. Outside any Canvas it goes under the scene's first Canvas.
    /// Change a template's look by editing its prefab.
    /// </summary>
    public static class TemplateMenu
    {
        private const string TemplateFolder = "Packages/com.irvanwang.mytools/Editor/Templates/";

        /// <summary>A TabSystem with a row of tab buttons and their pages, already linked.</summary>
        [MenuItem("GameObject/UI/Tab System", false, 2100)]
        private static void CreateTabSystem(MenuCommand command)
        {
            Create("Tab System", command);
        }

        private static void Create(string template, MenuCommand command)
        {
            string path = TemplateFolder + template + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"MyTools: no template prefab at {path}.");
                return;
            }
            GameObject parent = command.context as GameObject;
            if (parent == null)
            {
                parent = Selection.activeGameObject;
            }
            if (parent == null || parent.GetComponentInParent<Canvas>(true) == null)
            {
                Canvas canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Exclude);
                parent = canvas != null ? canvas.gameObject : null;
                if (parent == null)
                {
                    Debug.LogWarning($"MyTools: no Canvas in the scene; {template} is placed at the root, put it under one.");
                }
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            instance.name = template;
            if (parent != null)
            {
                GameObjectUtility.SetParentAndAlign(instance, parent);
            }
            GameObjectUtility.EnsureUniqueNameForSibling(instance);
            Undo.RegisterCreatedObjectUndo(instance, "Create " + template);
            Selection.activeGameObject = instance;
        }
    }
}
