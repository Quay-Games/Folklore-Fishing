using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(DisableInputActionData))]
    public class DisableInputActionNode : BaseNode
    {
        public DisableInputActionData DIAData => (DisableInputActionData)NodeData;

        public DisableInputActionNode()
        {

        }
        public DisableInputActionNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
            : base(_position, _editorWindow, _graphView, "USS/Nodes/NodeStyleSheet", "Disable Input Action", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            DisableInputActionData data = new DisableInputActionData();
            SaveData(data);
            data.ActionType.Value = DIAData.ActionType.Value;
            data.DisableEnable.Value = DIAData.DisableEnable.Value;
            return data;
        }
    }
}
