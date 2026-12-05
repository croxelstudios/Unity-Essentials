using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class NamedListAttribute : BasePropertyRefAttribute
{
    public bool draggable;
    public bool hideHeader;
    public string[] sizeChangedMethodNames;

    public NamedListAttribute(string propArrayName, params string[] sizeChangedMethodName) : base(propArrayName)
    {
        draggable = true;
        hideHeader = false;
        sizeChangedMethodNames = sizeChangedMethodName;
    }

    public NamedListAttribute(string propArrayName, bool draggable, params string[] sizeChangedMethodName) : base(propArrayName)
    {
        this.draggable = draggable;
        hideHeader = false;
        sizeChangedMethodNames = sizeChangedMethodName;
    }

    public NamedListAttribute(string propArrayName, bool draggable, bool hideHeader, params string[] sizeChangedMethodName) : base(propArrayName)
    {
        this.draggable = draggable;
        this.hideHeader = hideHeader;
        sizeChangedMethodNames = sizeChangedMethodName;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(NamedListAttribute))]
public class NamedListAttribute_Drawer : PropertyDrawer
{
    static Dictionary<SerializedPropertyData, ReorderableOperation> reorderableLists;
    static Dictionary<SerializedPropertyData, int> lastFrame;
    static List<SerializedPropertyData> toRemove;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        property.Next(true);

        if ((property == null) || !property.isArray)
            return 0;

        if (TryGetReorderableOperation(property, out ReorderableOperation operation))
            return operation.GetHeight();
        else return 0f;

        #region Each element version
        // NOTE: This is the way of doing it for each element,
        // but the problem is this doesn't update the names array

        //if (!GetData(property, out SerializedProperty name, out int index))
        //    return EditorGUI.GetPropertyHeight(property);

        //float propertyHeight;
        //if (property.isExpanded)
        //{
        //    propertyHeight = EditorGUI.GetPropertyHeight(name);

        //    if ((property.type == typeof(UnityEvent).Name) ||
        //        (property.type == typeof(DXEvent).Name)) //Very crappy
        //        propertyHeight += EditorGUI.GetPropertyHeight(property, true);
        //    else
        //    {
        //        int count = 0;
        //        foreach (SerializedProperty child in property.GetChildren())
        //        {
        //            propertyHeight += EditorGUI.GetPropertyHeight(child, true);
        //            propertyHeight += 2;
        //            count++;
        //        }
        //        if (count <= 0) propertyHeight += EditorGUI.GetPropertyHeight(property, true);
        //    }
        //}
        //else propertyHeight = EditorGUIUtility.singleLineHeight;

        //float spacing = EditorGUIUtility.singleLineHeight / 4;

        //return propertyHeight + spacing;
        #endregion
    }

    public override void OnGUI(Rect rect, SerializedProperty property, GUIContent label)
    {
        property.Next(true);

        if ((property == null) || !property.isArray)
            return;

        if (TryGetReorderableOperation(property, out ReorderableOperation operation))
            operation.DoList(rect);

        property.serializedObject.ApplyModifiedProperties();

        #region Each element version
        // NOTE: This is the way of doing it for each element,
        // but the problem is this doesn't update the names array

        //if (!GetData(property, out SerializedProperty name, out int index))
        //    return;

        //rect.y += 2;
        //string n = name?.stringValue;
        //string elementNumber = index + ". ";
        //string elementTitle = n.IsNullOrEmpty() ? "Unnamed" : n;

        //float widthSum = -10f;
        //float widthMult = 1f;

        //property.isExpanded = EditorGUI.Foldout(new Rect(rect.x, rect.y,
        //    (rect.width * widthMult) + widthSum, EditorGUIUtility.singleLineHeight),
        //    property.isExpanded, property.isExpanded ? "" : elementNumber);

        //if (property.isExpanded)
        //{
        //    rect.x += 10;
        //    name.PropertyField(rect, widthSum, widthMult);

        //    float y = rect.y + EditorGUI.GetPropertyHeight(name) + 2;
        //    if ((property.type == typeof(UnityEvent).Name) ||
        //        (property.type == typeof(DXEvent).Name)) //Very crappy
        //        property.PropertyField(elementTitle, y, rect, widthSum, widthMult);
        //    else
        //    {
        //        int count = 0;
        //        foreach (SerializedProperty child in property.GetChildren())
        //        {
        //            child.PropertyField(y, rect, widthSum, widthMult);
        //            y += EditorGUI.GetPropertyHeight(child, new GUIContent(child.displayName), true);
        //            y += 2;
        //            count++;
        //        }
        //        if (count <= 0)
        //            property.PropertyField(elementTitle, y, rect, widthSum, widthMult);
        //    }
        //}
        //else
        //{
        //    rect.x += 35;
        //    rect.y -= 2;
        //    EditorGUI.LabelField(rect, elementTitle);
        //}
        #endregion
    }

    #region Each element version
    //bool GetData(SerializedProperty property, out SerializedProperty name, out int index)
    //{
    //    name = null;
    //    index = property.GetArrayElementIndex();
    //    if (index < 0)
    //        return false;
    //    name = GetNameProp(property, index);
    //    return true;
    //}

    //SerializedProperty GetNameProp(SerializedProperty property, int index)
    //{
    //    SerializedProperty namesArray = GetNamesProp(property);
    //    if (namesArray.arraySize <= index)
    //    {
    //        namesArray.arraySize = index + 1;
    //        property.serializedObject.ApplyModifiedProperties();
    //    }
    //    return namesArray.GetArrayElementAtIndex(index);
    //}
    #endregion

    bool TryGetReorderableOperation(SerializedProperty property, out ReorderableOperation operation)
    {
        operation = GetReorderableList(property);
        try
        { operation.GetHeight(); }
        catch
        {
            reorderableLists.Clear();
            operation = null;
            return false;
        }
        return true;
    }

    ReorderableOperation GetReorderableList(SerializedProperty property)
    {
        reorderableLists = reorderableLists.CreateIfNull();
        lastFrame = lastFrame.CreateIfNull();
        toRemove = toRemove.CreateIfNull();
        //EditorApplication.update += OnUpdate;

        foreach (ReorderableOperation op in reorderableLists.Values)
            if (!op.IsValid())
            {
                reorderableLists.Clear();
                break;
            }

        SerializedPropertyData propertyData = new SerializedPropertyData(property);
        SerializedObject serializedObject = property.serializedObject;

        NamedListAttribute att = attribute as NamedListAttribute;
        ValueReference[] names = GetNameProps(property, att.propPath, out ValueReference namesArray);

        ReorderableOperation operation;
        if (!reorderableLists.TryGetValue(propertyData, out operation))
        {
            ReorderableOperation.ArraySizeChangeDelegate[] methods =
                GetMethodProp(serializedObject.targetObject, att.sizeChangedMethodNames);
            bool draggable = att.draggable;
            bool hideHeader = att.hideHeader;

            operation = new ReorderableOperation(property, names, namesArray, draggable, hideHeader, methods);
            reorderableLists.Add(propertyData, operation);
            serializedObject.ApplyModifiedProperties();
        }
        operation.names = names;
        operation.namesArray = namesArray;
        property.arraySize = names.Length;
        lastFrame.Set(propertyData, EditorTime.frameCount);
        return operation;
    }

    static ReorderableOperation.ArraySizeChangeDelegate[] GetMethodProp(
        object target, string[] methodNames)
    {
        if (methodNames.IsNullOrEmpty())
            return null;

        ReorderableOperation.ArraySizeChangeDelegate[] result =
            new ReorderableOperation.ArraySizeChangeDelegate[methodNames.Length];
        for (int i = 0; i < methodNames.Length; i++)
            if (!methodNames[i].IsNullOrEmpty())
            {
                result[i] = ReflectionTools.GetDelegate<ReorderableOperation.ArraySizeChangeDelegate>(
                    methodNames[i], target);
            }
        return result;
    }

    static ValueReference[] GetNameProps(SerializedProperty property, string propPath, out ValueReference namesArray)
    {
        SerializedProperty obj = property.GetParent();
        int upParents = propPath.Occurrences("/.");
        propPath = propPath.Replace("/.", "");
        for (int i = 0; i < upParents; i++)
            obj = obj.GetParent();

        SerializedProperty[] serializedProps = obj.GetSerializedProperties(propPath, out SerializedProperty namesArrayProp, true);
        ValueReference[] names;
        namesArray = new ValueReference(namesArrayProp);
        if (!serializedProps.IsNullOrEmpty())
        {
            names = new ValueReference[serializedProps.Length];
            for (int i = 0; i < serializedProps.Length; i++)
                names[i] = new ValueReference(serializedProps[i]);
        }
        else
        {
            ReflectionTools.ObjectInfo[] nameInfos =
                ReflectionTools.GetObjectInfos(ReflectionTools.GetFieldValue(obj), propPath,
                out ReflectionTools.ObjectInfo namesArrayInfo);
            names = new ValueReference[nameInfos.Length];
            for (int i = 0; i < nameInfos.Length; i++)
                names[i] = new ValueReference(nameInfos[i]);
            if ((namesArrayProp == null) || (!ReferenceEquals(namesArrayInfo.obj, namesArrayProp.serializedObject.targetObject)))
                namesArray = new ValueReference(namesArrayInfo);
        }
        return names;
    }

    //NOTE: Use reflection to skip non-serialized fields?
    //static string[] GetNameProps(SerializedProperty property, string propPath, out ReflectionTools.ObjectInfo namesArray)
    //{
    //    SerializedProperty obj = property.GetParent();
    //    int upParents = propPath.Occurrences("/.");
    //    propPath = propPath.Replace("/.", "");
    //    for (int i = 0; i < upParents; i++)
    //        obj = obj.GetParent();
    //    return ReflectionTools.GetValues<string>(ReflectionTools.GetFieldValue(obj), propPath, out namesArray);
    //}

    //static bool SetNameProps(SerializedProperty property, string propPath, string[] values)
    //{
    //    SerializedProperty obj = property.GetParent();
    //    int upParents = propPath.Occurrences("/.");
    //    propPath = propPath.Replace("/.", "");
    //    for (int i = 0; i < upParents; i++)
    //        obj = obj.GetParent();
    //    return ReflectionTools.SetValues(ReflectionTools.GetFieldValue(obj), propPath, values);
    //}

    //static bool SetNamesArray(ReflectionTools.ObjectInfo namesArray, ICollection newArray)
    //{
    //    return ReflectionTools.SetFieldValue(namesArray, newArray);
    //}

    public struct ValueReference
    {
        SerializedProperty serializedProperty;
        ReflectionTools.ObjectInfo objectInfo;

        public ValueReference(SerializedProperty serializedProperty)
        {
            this.serializedProperty = serializedProperty;
            objectInfo = new ReflectionTools.ObjectInfo();
        }

        public ValueReference(ReflectionTools.ObjectInfo objectInfo)
        {
            serializedProperty = null;
            this.objectInfo = objectInfo;
        }

        public void PropertyField_Text(Rect rect, string label, float widthSum = -10f, float widthMult = 1f)
        {
            if (serializedProperty != null)
                serializedProperty.OnGUIChildDraw(label, rect, widthSum, widthMult);
            //serializedProperty.PropertyField(label, rect, widthSum, widthMult);
            else if (!objectInfo.IsNull())
            {
                rect = new Rect(rect.x + 10, rect.y, (rect.width * widthMult) + widthSum, EditorGUIUtility.singleLineHeight);
                string value = ReflectionTools.GetFieldValue(objectInfo) as string;
                value = EditorGUI.TextField(rect, label, value);
                ReflectionTools.SetFieldValue(objectInfo, value);
            }
        }

        public float GetPropertyHeight_Text()
        {
            if (serializedProperty != null)
                return EditorGUI.GetPropertyHeight(serializedProperty, true);
            else if (!objectInfo.IsNull())
                return EditorGUIUtility.singleLineHeight;
            else return 0f;
        }

        public string GetText()
        {
            if (serializedProperty != null)
                return serializedProperty.stringValue;
            else if (!objectInfo.IsNull())
                return ReflectionTools.GetFieldValue(objectInfo) as string;
            else return null;
        }

        public void SetText(string text)
        {
            if (serializedProperty != null)
                serializedProperty.stringValue = text;
            else if (!objectInfo.IsNull())
                ReflectionTools.SetFieldValue(objectInfo, text);
        }

        public void ArrayAdd()
        {
            if (serializedProperty != null)
                serializedProperty.arraySize++;
            else if (!objectInfo.IsNull())
            {
                Type type = objectInfo.Type();
                object array = ReflectionTools.GetFieldValue(objectInfo);
                if (type.IsOrInheritsFrom(typeof(Array)))
                {
                    int length = 1;
                    Array arr = null;
                    bool arrayValid = false;
                    if (array != null)
                    {
                        arr = array as Array;
                        length = arr.Length + 1;
                        arrayValid = true;
                    }
                    Array newArray = Array.CreateInstance(type.GetElementType(), length);
                    if (arrayValid) Array.Copy(arr, newArray, arr.Length);
                    ReflectionTools.SetFieldValue(objectInfo, newArray);
                }
            }
        }

        public void ArrayDelete(int index)
        {
            if (serializedProperty != null)
                serializedProperty.DeleteArrayElementAtIndex(index);
            else if (!objectInfo.IsNull())
            {
                object array = ReflectionTools.GetFieldValue(objectInfo);
                if (array is Array arr)
                {
                    Array newArray = Array.CreateInstance(arr.GetType().GetElementType(), arr.Length - 1);
                    if (index > 0)
                        Array.Copy(arr, 0, newArray, 0, index);
                    if (index < arr.Length - 1)
                        Array.Copy(arr, index + 1, newArray, index, arr.Length - index - 1);
                    ReflectionTools.SetFieldValue(objectInfo, newArray);
                }
            }
        }
    }

    public class ReorderableOperation
    {
        SerializedProperty array;
        SerializedObject serializedObject;
        public ValueReference[] names;
        public ValueReference namesArray;
        ReorderableList list;
        int lastIndex;
        public event ArraySizeChangeDelegate onArraySizeChange;
        public delegate void ArraySizeChangeDelegate(int size);

        public ReorderableOperation(SerializedProperty property, ValueReference[] names, ValueReference namesArray,
            bool draggable = true, bool hideHeader = false, ArraySizeChangeDelegate[] sizeChangeMethods = null)
        {
            array = property;
            serializedObject = property.serializedObject;
            this.names = names;
            this.namesArray = namesArray;
            list = null;
            lastIndex = 0;
            onArraySizeChange = null;
            if (!sizeChangeMethods.IsNullOrEmpty())
                for (int i = 0; i < sizeChangeMethods.Length; i++)
                    if (sizeChangeMethods[i] != null)
                        onArraySizeChange += sizeChangeMethods[i];
            list = new ReorderableList(serializedObject, array, draggable, true, true, true)
            {
                elementHeightCallback = ElementHeightCallback,
                drawHeaderCallback = DrawListHeader,
                drawElementCallback = DrawElement,
                onSelectCallback = OnSelectElement,
                onReorderCallback = OnReorderList,
                onAddCallback = OnAddElement,
                onRemoveCallback = OnRemoveElement
            };
            if (hideHeader)
                list.headerHeight = 0f;
        }

        void NameArrayChanged()
        {
            onArraySizeChange?.Invoke(array.arraySize);
        }

        public float GetHeight()
        {
            return list.GetHeight();
        }

        public bool IsValid()
        {
            try
            { return (serializedObject != null) && (serializedObject.targetObject != null); }
            catch
            { return false; }
        }

        #region ReorderableList callbacks
        void DrawListHeader(Rect rect)
        {
            if (list.headerHeight > 0f)
                EditorGUI.LabelField(rect, array.GetLabel());
        }

        private float ElementHeightCallback(int index)
        {
            SerializedProperty element = list.serializedProperty.GetArrayElementAtIndex(index);
            float propertyHeight;
            if (element.isExpanded)
            {
                propertyHeight = names[index].GetPropertyHeight_Text();

                if ((element.type == typeof(UnityEvent).Name) ||
                    (element.type == typeof(DXEvent).Name)) //TO DO: Very crappy
                    propertyHeight += EditorGUI.GetPropertyHeight(element, true);
                else
                {
                    int count = 0;
                    foreach (SerializedProperty child in element.GetChildren())
                    {
                        propertyHeight += EditorGUI.GetPropertyHeight(child, true);
                        count++;
                    }
                    if (count <= 0) propertyHeight += EditorGUI.GetPropertyHeight(element, true);
                }
            }
            else propertyHeight = EditorGUIUtility.singleLineHeight;

            float spacing = EditorGUIUtility.singleLineHeight / 4;

            return propertyHeight + spacing;
        }

        void DrawElement(Rect rect, int index, bool isActive, bool isFocused)
        {
            SerializedProperty element = list.serializedProperty.GetArrayElementAtIndex(index);
            ValueReference elementName = names[index];
            rect.y += 2;

            //We get the name property of our element so we can display this in our list
            string n = elementName.GetText();
            string elementNumber = index + ". ";
            string elementTitle = n.IsNullOrEmpty() ? "Unnamed" : n;

            float widthSum = -10f;
            float widthMult = 1f;

            float xoff = list.draggable ? 10f : -3f;
            element.isExpanded = EditorGUI.Foldout(new Rect(rect.x + xoff, rect.y,
                (rect.width * widthMult) + widthSum, EditorGUIUtility.singleLineHeight),
                element.isExpanded, element.isExpanded ? "" : elementNumber);

            if (element.isExpanded)
            {
                //Draw name
                elementName.PropertyField_Text(rect, element.displayName, widthSum, widthMult);

                //Draw event
                EditorGUI.BeginChangeCheck();
                float y = rect.y + elementName.GetPropertyHeight_Text() + 2;
                if ((element.type == typeof(UnityEvent).Name) ||
                    (element.type == typeof(DXEvent).Name)) //TO DO: Very crappy
                    element.OnGUIChildDraw(new GUIContent(elementTitle));
                //element.PropertyField(elementTitle, y, rect, widthSum, widthMult);
                else
                {
                    int count = 0;
                    foreach (SerializedProperty child in element.GetChildren())
                    {
                        child.OnGUIChildDraw(y, rect, widthSum, widthMult);
                        //child.PropertyField(y, rect, widthSum, widthMult);
                        y += EditorGUI.GetPropertyHeight(child, new GUIContent(child.GetLabel()), true);
                        count++;
                    }
                    if (count <= 0)
                        element.OnGUIChildDraw(elementTitle);
                    //element.PropertyField(elementTitle, y, rect, widthSum, widthMult);
                }
                if (EditorGUI.EndChangeCheck())
                    serializedObject.ApplyModifiedProperties();
            }
            else
            {
                rect.x += 35f;
                rect.y -= 3f;
                EditorGUI.LabelField(rect, elementTitle);
            }
        }

        public void DoLayoutList()
        {
            list.DoLayoutList();
        }

        public void DoList(Rect rect)
        {
            list.DoList(rect);
        }

        void OnSelectElement(ReorderableList list)
        {
            lastIndex = list.index;
        }

        void OnReorderList(ReorderableList list)
        {
            #region Reorder names
            string selectedString = names[lastIndex].GetText();
            if (list.index > lastIndex)
                for (int i = lastIndex + 1; i <= list.index; i++)
                    names[i - 1].SetText(names[i].GetText());
            else if (list.index < lastIndex)
                for (int i = lastIndex - 1; i >= list.index; i--)
                    names[i + 1].SetText(names[i].GetText());
            names[list.index].SetText(selectedString);
            #endregion

            lastIndex = list.index;

            serializedObject.ApplyModifiedProperties();
        }

        void OnAddElement(ReorderableList list)
        {
            namesArray.ArrayAdd();

            new ReorderableList.Defaults().DoAddButton(list);

            lastIndex = list.index;

            serializedObject.ApplyModifiedProperties();
            NameArrayChanged();
        }

        void OnRemoveElement(ReorderableList list)
        {
            namesArray.ArrayDelete(lastIndex);

            new ReorderableList.Defaults().DoRemoveButton(list);

            lastIndex = list.index;

            serializedObject.ApplyModifiedProperties();
            NameArrayChanged();
        }
        #endregion
    }

    //void OnUpdate()
    //{
    //    foreach (KeyValuePair<SerializedPropertyData, int> last in lastFrame)
    //        if (EditorTime.frameCount - last.Value > 2)
    //            toRemove.Add(last.Key);
    //    foreach (SerializedPropertyData data in toRemove)
    //    {
    //        reorderableLists.Remove(data);
    //        lastFrame.Remove(data);
    //    }
    //    toRemove.Clear();
    //}
}
#endif
