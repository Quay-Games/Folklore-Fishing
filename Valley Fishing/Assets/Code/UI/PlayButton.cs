using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PlayButton : ButtonVoiceOverComponent {



	#region Public Methods

	public override bool ButtonClicked(bool buttonInteractable) {
		if (!buttonInteractable) {
			return false;
		}
		ProgressionManager.Instance.wipeProgressAndRestart();
        return false;
	}

	#endregion
}
