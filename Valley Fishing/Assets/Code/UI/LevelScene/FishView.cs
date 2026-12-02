using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FishView : GameUIItem {

	#region Serialized Fields

	[SerializeField] private Image fishImage;
	[SerializeField] private GameObject star;
	[SerializeField] private TMP_Text fishText;
	[SerializeField]private string[] fishCaughtTexts;
    public Action FishCatchLineToPlay { get; set; }

    #endregion

    #region Public Properties
    public override UIType ButtonType { get => UIType.LevelCatchUI; set => throw new System.NotImplementedException(); }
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
		int randomCaughtTextIndex = UnityEngine.Random.Range(0, fishCaughtTexts.Length);
		fishText.text = fishCaughtTexts[randomCaughtTextIndex] + " " + GameManager.Instance.CurrentFish.FishData.ItemName + "!";
		fishText.gameObject.SetActive(enable);
		if (enable) {
			base.OnEnable();
            PlayCorrectFishCatchSFX();
			//if we have a vocal override node listening, then we fire the event for it to play its own line
			if(FishCatchLineToPlay != null)
            {
                FishCatchLineToPlay.Invoke();
            } else
			{
				AudioManager.Instance.PlayVoiceOver(GameManager.Instance.CurrentFish.FishData.fishCatchAudio);
			}

        }	else {
            base.OnDisable();

            if (InventoryManager.Instance.TotalOwnedBaits == 0 && !ProgressionManager.Instance.inTutorial) {
				SceneManager.LoadScene(LevelManager.CalvinShore);
				return;
			} else
			{
				if(InventoryManager.Instance.TotalOwnedBaits == 0 && ProgressionManager.Instance.inTutorial)
				{
                    GameManager.Instance.LevelController.SetState(LevelController.State.Cutscene);
                } else
				{

                    GameManager.Instance.LevelController.SetState(LevelController.State.Idle);
                }
            }
        }
	}

	#endregion


	#region Private Methods

	private void DisableUI(bool value) {
		if (GameManager.Instance.LevelController.CurrentState == LevelController.State.FishCaught && AudioManager.Instance.CanSkip) {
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

	#endregion

}
