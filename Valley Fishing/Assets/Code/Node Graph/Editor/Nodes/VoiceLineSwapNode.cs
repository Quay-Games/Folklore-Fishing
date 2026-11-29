using UnityEngine;

namespace Project.DialogueEditor
{
    [NodeDataType(typeof(VoiceLineSwapData))]
    public class VoiceLineSwapNode : BaseNode
    {
        public VoiceLineSwapData VLSData => (VoiceLineSwapData)NodeData;

        public VoiceLineSwapNode()
        {
        }

        public VoiceLineSwapNode(Vector2 _position, NodeGraphEditorWindow _editorWindow, NodeGraphView _graphView, BaseData _data = null)
            : base(_position, _editorWindow, _graphView, "USS/Nodes/DialogueNodeStyleSheet", "Voice Line Swap", _data)
        {
            AddGenericPorts();
        }

        public override BaseData Save()
        {
            VoiceLineSwapData data = new VoiceLineSwapData();
            SaveData(data);
            data.LineToListenFor.Value = VLSData.LineToListenFor.Value;
            data.LineToSubstitute.Value = VLSData.LineToSubstitute.Value;
            data.ProgressGraph.Value = VLSData.ProgressGraph.Value;

            return data;
        }
    }
}
