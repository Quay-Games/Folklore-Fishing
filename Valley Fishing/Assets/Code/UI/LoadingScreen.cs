using Project.DialogueEditor;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
	[SerializeField] private GameObject image;
	public void Awake() {
		image.SetActive(true);
	}
	public IEnumerator Start() {
		while (NodeGraphManager.Instance.CurrentNodeData is not ShowHideUIData) {
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		while (NodeGraphManager.Instance.CurrentNodeData is ShowHideUIData) {
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		image.SetActive(false);
	}
}
