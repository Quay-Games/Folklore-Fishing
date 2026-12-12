using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Project.DialogueEditor {
	//A class whose job is to oversee the running of the node graph, but not control the behavior 
	//of individual nodes.
	public class NodeGraphManager : Singleton<NodeGraphManager>
	{
        [SerializeField] public NodeGraphDataContainer currentGraph;
        [SerializeField] public bool DebugMode = false;

        #region Properties
        public BaseData CurrentNodeData { get; set; }

        #endregion
        private Coroutine graphRun;
        private bool tutorialChain = false;

        public void LoadNewNodeGraph(NodeGraphDataContainer newGraph)
		{
            if(graphRun != null)
            {
                //kill old node graph instances
                StopCoroutine(graphRun);
            }
            currentGraph = newGraph;
            tutorialChain = false;
            CurrentNodeData = currentGraph.getStartData();
			if (CurrentNodeData != null)
			{
				graphRun = StartCoroutine(RunNodeGraph());
			}

		}

		private IEnumerator RunNodeGraph()
		{
			bool running = true;
			while (running)
			{
                if(DebugMode)
                {
                    Debug.Log($"Running node {CurrentNodeData.GetType().Name}");
                }
                yield return this.CurrentNodeData.Run();
				running = ChooseNextNode();
			}

			if(tutorialChain)
            {
                ProgressionManager.Instance.progressTutorial();
            }
        }

		//the idea here is to set the next instance of currentnode
		private bool ChooseNextNode()
		{
			//branch types will have a unique way of choosing the next node
			if (this.CurrentNodeData is BranchingTypeData)
			{
				CurrentNodeData = GetNodeByGuid((this.CurrentNodeData as BranchingTypeData).GetChosenNodeGuid());
			}
			else if (this.CurrentNodeData is EndData)
			{
				switch ((CurrentNodeData as EndData).EndNodeType.Value)
				{
					case EndNodeType.ReturnToStart:
						CurrentNodeData = currentGraph.getStartData();
						break;
					case EndNodeType.ProgressToNextTutorial:
                        tutorialChain = true;
                        return false;
                    default:
						//this statement is what allows the end note to actually end
						return false;
				}
				ProgressionManager.Instance.CompleteLatestTutorial();
			}
			else
			{
				//for normal nodes which just do their job and go on to the next node
				CurrentNodeData = GetNextNode(CurrentNodeData);
			}
			if (CurrentNodeData != null)
			{
				return true;
			}
			else
			{
				return false;
			}
		}

        private BaseData GetNodeByGuid(string targetNodeGuid)
        {
            //some null checks from Codex that I may remove, makes the method kinda bloated
            if (currentGraph == null || string.IsNullOrEmpty(targetNodeGuid))
            {
                return null;
            }

            if (currentGraph.NodeDatas == null)
            {
                Debug.LogWarning($"Dialogue '{currentGraph.name}' has no node data.");
                return null;
            }

            BaseData nodeData = currentGraph.NodeDatas.Find(node => node != null && node.NodeGuid == targetNodeGuid);
            if (nodeData == null)
            {
                Debug.LogWarning($"Dialogue '{currentGraph.name}' could not find node '{targetNodeGuid}'.");
            }

            return nodeData;
        }

        private BaseData GetNodeByNodePort(DialogueData_Port nodePort)
        {
            if (nodePort == null)
            {
                return null;
            }

            return GetNodeByGuid(nodePort.InputGuid);
        }
        private BaseData GetNextNode(BaseData baseNodeData)
        {
            //some null checks from Codex that I may remove

            if (currentGraph.NodeLinkDatas == null)
            {
                Debug.LogWarning($"Dialogue '{currentGraph.name}' has no link data.");
                return null;
            }

            NodeGraphDataContainer.NodeLinkData nodeLinkData = currentGraph.NodeLinkDatas.Find(edge => edge.BaseNodeGuid == baseNodeData.NodeGuid);
            if (nodeLinkData == null || string.IsNullOrEmpty(nodeLinkData.TargetNodeGuid))
            {
                Debug.LogWarning($"Dialogue '{currentGraph.name}' has no outgoing link from {baseNodeData.GetType().Name} '{baseNodeData.NodeGuid}'.");
                return null;
            }

            return GetNodeByGuid(nodeLinkData.TargetNodeGuid);
        }
    }
}
