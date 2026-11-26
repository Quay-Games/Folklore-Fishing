using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FishView : MonoBehaviour {

	#region Serialized Fields

	[SerializeField] private Image fishImage;
	[SerializeField] private GameObject star;
	[SerializeField] private TMP_Text fishText;
	[SerializeField]private string[] fishCaughtTexts;
	[SerializeField] private float writeSpeed;

	#endregion


	#region Mono Behaviours

	public void Start() {
		GameManager.Instance.InputController.OnClick -= DisableFishUI;
		GameManager.Instance.InputController.OnSkip -= DisableFishUI;
		GameManager.Instance.InputController.OnClick += DisableFishUI;
		GameManager.Instance.InputController.OnSkip += DisableFishUI;
		AudioManager.Instance.OnVoiceLineOver -= DisableUI;
		AudioManager.Instance.OnVoiceLineOver += DisableUI;
	}

	public void OnDestroy() {
		if(GameManager.Instance == null) {
			return;
		}
		GameManager.Instance.InputController.OnClick -= DisableFishUI;
		GameManager.Instance.InputController.OnSkip -= DisableFishUI;
		AudioManager.Instance.OnVoiceLineOver -= DisableUI;
	}

	#endregion


	#region Public Methods

	public void EnableFishUI(bool enable) {
		fishImage.sprite = GameManager.Instance.CurrentFish.FishData.ItemImage;
		fishImage.gameObject.SetActive(enable);
		star.SetActive(enable);
		int randomCaughtTextIndex = Random.Range(0, fishCaughtTexts.Length);
		fishText.text = fishCaughtTexts[randomCaughtTextIndex] + " " + GameManager.Instance.CurrentFish.FishData.ItemName + "!";
		fishText.gameObject.SetActive(enable);
		StartCoroutine(WriteText());		
		if (enable) {
			PlayCorrectFishCatchSFX();
			AudioManager.Instance.PlayVoiceOver(GameManager.Instance.CurrentFish.FishData.fishCatchAudio);
		}	else {
			if(InventoryManager.Instance.TotalOwnedBaits == 0) {
				SceneManager.LoadScene(LevelManager.CalvinShore);
				return;
			}
			GameManager.Instance.LevelController.SetState(LevelController.State.Idle);
		}
	}

	#endregion


	#region Private Methods

	private void DisableUI(bool value) {
		if (GameManager.Instance.LevelController.CurrentState == LevelController.State.FishCaught) {
			EnableFishUI(false);
		}
	}

	public void DisableFishUI() {
		//if (GameManager.Instance.LevelController.StateLocked) {
		//	return;
		//}
		//bool allreadyDisabled = true;
		//for (int i = 0; i < InventoryManager.Instance.FishDatas.Datas.Length; i++) {
		//	if (fishUis[i].activeSelf) {
		//		allreadyDisabled = false;
		//	}
		//}
		//if (allreadyDisabled) {
		//	return;
		//}
		//EnableFishUI(false);
		//AudioManager.Instance.SkipVoiceOver();
		//if (GameManager.Instance.LevelController.CurrentState == LevelController.State.FishCaught) {
		//	AudioManager.Instance.PlayOneShot(FMODManager.Instance.BaitBoxOpen);
		//	GameManager.Instance.LevelController.SetState(LevelController.State.Idle);
		//}
	}

	private void PlayCorrectFishCatchSFX()
	{
		switch(GameManager.Instance.CurrentFish.FishData.catchSFX)
		{
			case FishDatas.FishData.CatchSFX.DEFAULT:
                AudioManager.Instance.PlayOneShot(FMODManager.Instance.FishCatch);
				break;
			case FishDatas.FishData.CatchSFX.BOSS:
                AudioManager.Instance.PlayOneShot(FMODManager.Instance.BossCatch);
                break;
        }
    }

	private IEnumerator WriteText() {
		string text = fishText.text;
		fishText.text = "";
		string currentText = "";
		for (int i = 0; i < text.ToCharArray().Length; i++) {
			currentText += text.ToCharArray()[i];
			yield return new WaitForSeconds(writeSpeed);
			fishText.text = currentText;
		}
	}

	#endregion

}
