using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PlayButton : ButtonVoiceOverComponent {



	#region Public Methods

	public override bool ButtonClicked(bool buttonInteractable) {
		if (!buttonInteractable) {
			return false;
		}
        SceneManager.LoadScene((int)ProgressionManager.Instance.GetSceneNeededByLatestTutorial());
        return false;
	}

	#endregion
}
