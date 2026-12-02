using UnityEngine;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(ProgressTutorialData))]
    public class ProgressTutorialNode : BaseNode
    {

        private ProgressTutorialData PTData => (ProgressTutorialData)NodeData;

        public ProgressTutorialNode()
        {
        }

        public ProgressTutorialNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
        : base(_position, _editorWindow, _graphView, "USS/Nodes/EndNodeStyleSheet", "Progress to Next Tutorial", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            ProgressTutorialData nodeData = new ProgressTutorialData();
            SaveData(nodeData);
            return nodeData;
        }
    }
}
