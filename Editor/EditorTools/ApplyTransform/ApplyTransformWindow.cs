using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WizardUtils.EditorTools.ApplyTransform
{

    public class ApplyTransformWindow : EditorWindow
    {
        public bool IsPopup;

        private static bool applyPosition = true;
        private static bool applyRotation = true;
        private static bool applyScale = true;

        [MenuItem("CONTEXT/Transform/Apply Transform...")]
        private static void OpenContextMenu()
        {
            var window = CreateInstance<ApplyTransformWindow>();
            window.titleContent = new GUIContent("WizardUtils ApplyTransform");
            window.IsPopup = true;
            window.minSize = new Vector2(250, 120);
            window.maxSize = new Vector2(250, 120);
            window.ShowAuxWindow();
        }

        private void OnLostFocus()
        {
            if (IsPopup)
                Close();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Apply Transform", EditorStyles.boldLabel);

            applyPosition = EditorGUILayout.Toggle("Position", applyPosition);
            applyRotation = EditorGUILayout.Toggle("Rotation", applyRotation);
            applyScale = EditorGUILayout.Toggle("Scale", applyScale);

            GUILayout.FlexibleSpace();

            using (new EditorGUI.DisabledScope(
                       Selection.gameObjects.Length == 0 ||
                       (!applyPosition && !applyRotation && !applyScale)))
            {
                if (GUILayout.Button("Apply", GUILayout.Height(30)))
                    ApplyToSelected();
            }
        }

        private void ApplyToSelected()
        {
            GameObject[] selected = Selection.gameObjects;

            if (selected.Length == 0)
                return;

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Transform");

            foreach (GameObject go in selected)
            {
                if (go != null)
                    Apply(go.transform);
            }

            Undo.CollapseUndoOperations(undoGroup);

            if (IsPopup)
                Close();
        }

        private void Apply(Transform parent)
        {
            var transforms = new List<Transform> { parent };

            foreach (Transform child in parent)
                transforms.Add(child);

            Undo.RecordObjects(transforms.ToArray(), "Apply Transform");

            if (applyRotation)
                ApplyOperation(parent, resetRotation);

            if (applyPosition)
                ApplyOperation(parent, resetPosition);

            if (applyScale)
                ApplyOperation(parent, resetScale);

            foreach (Transform transform in transforms)
                PrefabUtility.RecordPrefabInstancePropertyModifications(transform);
        }

        private static void ApplyOperation(Transform parent, Action<Transform> reset)
        {
            var children = new List<TransformState>();

            foreach (Transform child in parent)
                children.Add(new TransformState(child));

            reset(parent);

            foreach (TransformState state in children)
                state.Restore();
        }

        private readonly Action<Transform> resetRotation =
            t => t.localRotation = Quaternion.identity;
        private readonly Action<Transform> resetPosition =
            t => t.localPosition = Vector3.zero;
        private readonly Action<Transform> resetScale =
            t => t.localScale = Vector3.one;

        private struct TransformState
        {
            private readonly Transform Transform;
            private readonly Vector3 WorldPosition;
            private readonly Quaternion WorldRotation;
            private readonly Vector3 WorldScale;

            public TransformState(Transform transform)
            {
                this.Transform = transform;
                WorldPosition = transform.position;
                WorldRotation = transform.rotation;
                WorldScale = transform.lossyScale;
            }

            public void Restore()
            {
                if (Transform == null)
                    return;

                Transform.SetPositionAndRotation(WorldPosition, WorldRotation);

                Vector3 parentScale = Transform.parent != null
                    ? Transform.parent.lossyScale
                    : Vector3.one;

                Transform.localScale = Divide(WorldScale, parentScale);
            }

            private static Vector3 Divide(Vector3 a, Vector3 b)
            {
                return new Vector3(
                    Mathf.Abs(b.x) > 0.000001f ? a.x / b.x : a.x,
                    Mathf.Abs(b.y) > 0.000001f ? a.y / b.y : a.y,
                    Mathf.Abs(b.z) > 0.000001f ? a.z / b.z : a.z
                );
            }
        }
    }


}
