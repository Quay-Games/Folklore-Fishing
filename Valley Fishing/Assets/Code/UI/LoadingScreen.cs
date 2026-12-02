using Project.DialogueEditor;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
	[SerializeField] private GameObject image;
	public void Start() {
		if(ProgressionManager.Instance.loading)
        {
            image.SetActive(true);
            StartCoroutine(ListenForLoadEnd());
        }
    }
	public IEnumerator ListenForLoadEnd() {
		while (ProgressionManager.Instance.loading) {
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForEndOfFrame();
		image.SetActive(false);
	}
}
