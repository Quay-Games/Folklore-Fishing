using FMODUnity;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonVoiceOverComponent : GameUIItem, IPointerEnterHandler, ISelectHandler, IMoveHandler, ISubmitHandler
{
	#region Serialised Fields
	[SerializeField] public UIType buttonType;
    [SerializeField] protected EventReference HoverButtonSoundEventReference;
	[SerializeField] protected UnityEvent hoverEvent;
	[SerializeField] protected UnityEvent clickEvent;
	//im just gonna keep this one separate so we dont unlink all the buttons in the scene
    public override UIType ButtonType { get => buttonType; set => buttonType = value; }

    #endregion


    #region Properties

    public Action<UIType, ButtonVoiceOverComponent> SelectAction { get; set; }
	private Button ButtonReference { get; set; }
	public bool TutorialTriggered { get; set; }
	public Button Button {
		get {
			if (this.ButtonReference == null)
				this.ButtonReference = GetComponent<Button>();

			return this.ButtonReference;
		}
	}

    #endregion

    public virtual void OnPointerEnter(PointerEventData eventData) {
		GameManager.Instance.LastSelectedButton = gameObject;
		DoHoverEffect(); 
	}

	public virtual void OnSelect(BaseEventData eventData) {
		//dont let button VOComponents play their line if we are loading
		if(ProgressionManager.Instance.loading)
		{
            return;
        }
        if (GameManager.Instance.InputController.SelectionManuallySet) {
			GameManager.Instance.InputController.SelectionManuallySet = false;
			return;
		}
		GameManager.Instance.LastSelectedButton = gameObject;
		SelectAction?.Invoke(buttonType,this);
		if (this.TutorialTriggered) {
			this.TutorialTriggered = false;
			return;
		}
		DoHoverEffect();
	}

	public virtual void DoHoverEffect() {
		if (!HoverButtonSoundEventReference.IsNull) {
			AudioManager.Instance.PlayVoiceOver(HoverButtonSoundEventReference);			
		}
		hoverEvent?.Invoke();
	}

	public void OnMove(AxisEventData eventData) {
		if (eventData.moveDir == MoveDirection.Down) {
			if (this.Button.navigation.selectOnDown == null) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			}else if(!this.Button.navigation.selectOnDown.gameObject.activeSelf) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			}
		}
		if (eventData.moveDir == MoveDirection.Up) {
			if (this.Button.navigation.selectOnUp == null) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			} else if (!this.Button.navigation.selectOnUp.gameObject.activeSelf) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			}
		}
		if (eventData.moveDir == MoveDirection.Left) {
			if (this.Button.navigation.selectOnLeft == null) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			} else if (!this.Button.navigation.selectOnLeft.gameObject.activeSelf) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			}
		}
		if (eventData.moveDir == MoveDirection.Right) {
			if (this.Button.navigation.selectOnRight == null) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			} else if (!this.Button.navigation.selectOnRight.gameObject.activeSelf) {
				AudioManager.Instance.PlayOneShot(FMODManager.Instance.NavigationError);
			}
		}
	}

	public virtual void OnSubmit(BaseEventData eventData) {
		ButtonClicked(!InputManager.Instance.InputSwitched);
	}

	public virtual bool ButtonClicked(bool buttonInteractable) {
		//this is where a UI override node could step in
        if (!base.AllowUIPress(ButtonType))
        {
			//returns true because some subclasses of this will stop if true returns from this function,
			//which is what we want
            return true;
        }
        clickEvent?.Invoke();
		return buttonInteractable;
	}
}
