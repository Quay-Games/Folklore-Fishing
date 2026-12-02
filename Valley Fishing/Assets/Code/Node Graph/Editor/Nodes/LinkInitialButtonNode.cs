using UnityEngine;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(LinkInitialButtonData))]
    public class LinkInitialButtonNode : BaseNode
    {

        private LinkInitialButtonData LIBData => (LinkInitialButtonData)NodeData;

        public LinkInitialButtonNode()
        {
        }

        public LinkInitialButtonNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
        : base(_position, _editorWindow, _graphView, "USS/Nodes/EventNodeStyleSheet", "Link Current Button", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            LinkInitialButtonData nodeData = new LinkInitialButtonData();
            SaveData(nodeData);
            nodeData.buttonToLink.Value = LIBData.buttonToLink.Value;
            nodeData.direction.Value = LIBData.direction.Value;
            return nodeData;
        }
    }
}
