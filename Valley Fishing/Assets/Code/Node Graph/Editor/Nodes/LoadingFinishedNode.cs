using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(LoadingFinishedData))]
    public class LoadingFinishedNode : BaseNode
    {
        public LoadingFinishedNode()
        {

        }

        public LoadingFinishedNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
        : base(_position, _editorWindow, _graphView, "USS/Nodes/StartNodeStyleSheet", "Loading Finished", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            SaveData(NodeData);
            return NodeData;
        }
    }
}
