using UnityEngine;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(SetInitialButtonData))]
    public class SetInitialButtonNode : BaseNode
    {

        private SetInitialButtonData LIBData => (SetInitialButtonData)NodeData;

        public SetInitialButtonNode()
        {
        }

        public SetInitialButtonNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
        : base(_position, _editorWindow, _graphView, "USS/Nodes/EventNodeStyleSheet", "Set Current Button", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            SetInitialButtonData nodeData = new SetInitialButtonData();
            SaveData(nodeData);
            nodeData.buttonToLink.Value = LIBData.buttonToLink.Value;
            return nodeData;
        }
    }
}
