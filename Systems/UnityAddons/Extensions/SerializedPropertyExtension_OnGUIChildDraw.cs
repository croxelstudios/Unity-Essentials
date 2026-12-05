using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

public static class SerializedPropertyExtension_OnGUIChildDraw
{
    public static void OnGUIChildDraw(this SerializedProperty property, GUIContent label = null)
    {
        float height = EditorGUI.GetPropertyHeight(property, true);
        Rect rect = EditorGUILayout.GetControlRect(true, height);
        property.OnGUIChildDraw(label, rect);
    }

    public static void OnGUIChildDraw(this SerializedProperty property, string label)
    {
        float height = EditorGUI.GetPropertyHeight(property, true);
        Rect rect = EditorGUILayout.GetControlRect(true, height);
        property.OnGUIChildDraw(label, rect);
    }

    public static void OnGUIChildDraw(this SerializedProperty property, GUIContent label, Rect rect, float widthSum = -10f, float widthMult = 1f)
    {
        Rect nRect = new(rect.x + 10, rect.y, (rect.width * widthMult) + widthSum, EditorGUIUtility.singleLineHeight);
        property.OnGUIChildDraw(label, nRect);
    }

    public static void OnGUIChildDraw(this SerializedProperty property, string label, Rect rect, float widthSum = -10f, float widthMult = 1f)
    {
        property.OnGUIChildDraw(new GUIContent(label), rect, widthSum, widthMult);
    }

    public static void OnGUIChildDraw(this SerializedProperty property, Rect rect, float widthSum = -10f, float widthMult = 1f)
    {
        property.OnGUIChildDraw((GUIContent)null, rect, widthSum, widthMult);
    }

    public static void OnGUIChildDraw(this SerializedProperty property, float y, Rect rect, float widthSum = -10f, float widthMult = 1f)
    {
        property.OnGUIChildDraw(null, new Rect(rect.x + 10, y, (rect.width * widthMult) + widthSum, EditorGUIUtility.singleLineHeight));
    }

    public static void OnGUIChildDraw(this SerializedProperty property, GUIContent label, Rect rect)
    {
        GUIContent lb = (label != null) ? label : new GUIContent(property.GetLabel());
        EditorGUI.BeginProperty(rect, lb, property);
        EditorGUI.PropertyField(rect, property, lb);
        EditorGUI.EndProperty();
        property.serializedObject.ApplyModifiedProperties();
        PropertyMenuInterceptor.CheckRightClickArea(rect, property);
    }
}
#endif
