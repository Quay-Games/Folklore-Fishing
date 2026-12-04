using FMODUnity;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
#endif
using UnityEngine.UIElements;

[System.Serializable]
public class Container_EventReference : UIContainer
{
    public EventReference Value;

    public Container_EventReference(string newLabel = "") : base(newLabel)
    {
    }

#if UNITY_EDITOR
    private class EventReferenceHolder : ScriptableObject
    {
        public EventReference VoiceEvent;
    }

#endif

    public override void CreateUI(VisualElement mainContainer)
    {
#if UNITY_EDITOR
        Box boxContainer = new Box();
        boxContainer.AddToClassList("EventReferenceBox");

        Label label = new Label(Label.Length > 0 ? Label : "Voice Event");
        boxContainer.Add(label);

        EventReferenceHolder eventReferenceHolder = ScriptableObject.CreateInstance<EventReferenceHolder>();
        eventReferenceHolder.VoiceEvent = Value;
        SerializedObject serializedObject = new SerializedObject(eventReferenceHolder);

        SerializedProperty property = serializedObject.FindProperty("VoiceEvent");

        PropertyField propertyField = new PropertyField(property);
        propertyField.label = "";

        propertyField.Bind(serializedObject);

        propertyField.TrackPropertyValue(property, changedProperty =>
        {
            serializedObject.ApplyModifiedProperties();

            Value = eventReferenceHolder.VoiceEvent;
        });

        boxContainer.Add(propertyField);
        mainContainer.Add(boxContainer);
#endif
    }
}
