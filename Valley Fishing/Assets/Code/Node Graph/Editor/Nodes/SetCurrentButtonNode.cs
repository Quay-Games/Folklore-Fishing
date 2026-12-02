using UnityEngine;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(SetCurrentButtonData))]
    public class SetCurrentButtonNode : BaseNode
    {

        private SetCurrentButtonData LIBData => (SetCurrentButtonData)NodeData;

        public SetCurrentButtonNode()
        {
        }

        public SetCurrentButtonNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
        : base(_position, _editorWindow, _graphView, "USS/Nodes/EventNodeStyleSheet", "Set Current Button", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            SetCurrentButtonData nodeData = new SetCurrentButtonData();
            SaveData(nodeData);
            nodeData.buttonToLink.Value = LIBData.buttonToLink.Value;
            return nodeData;
        }
    }
}
