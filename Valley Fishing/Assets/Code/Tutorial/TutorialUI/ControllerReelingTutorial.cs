using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControllerReelingTutorial : GameUIItem
{

	[SerializeField] private GameObject gamepadObject;
	[SerializeField] private RectTransform joystick;
	[SerializeField] private float rotationSpeed;


	[SerializeField] private GameObject keybooardObject;
	[SerializeField] private UIType uiType; 
	[SerializeField] private Color offColour;
	[SerializeField] private Color onColour;
	[SerializeField] private Image leftKey;
	[SerializeField] private Image rightKey;
	[SerializeField] private float keySpeed;

	public override UIType ButtonType { get => uiType; set => throw new System.NotImplementedException(); }
	private float CurrentKeyTime { get; set; }
	private int CurrentKeyIndex { get; set; }

	public void OnEnable() {
		if (InputManager.Instance.CurrentDevice is Gamepad) {
			keybooardObject.SetActive(false);
			gamepadObject.SetActive(true);
		}
		else {
			this.CurrentKeyTime = 0;
			keybooardObject.SetActive(true);
			gamepadObject.SetActive(false);
		}
	}

	void Update(){
		if (InputManager.Instance.CurrentDevice is Gamepad) {
			keybooardObject.SetActive(false);
			gamepadObject.SetActive(true);
			joystick.Rotate(0, 0, rotationSpeed * Time.deltaTime);
		}
		else {
			keybooardObject.SetActive(true);
			gamepadObject.SetActive(false);
			this.CurrentKeyTime += Time.deltaTime;
			if (this.CurrentKeyTime > keySpeed) {
				if (this.CurrentKeyIndex == 0) {
					leftKey.color = onColour;
					rightKey.color = offColour;
					this.CurrentKeyIndex = 1;
				}
				else {
					leftKey.color = offColour;
					rightKey.color = onColour;
					this.CurrentKeyIndex = 0;
				}
				this.CurrentKeyTime = 0;
			}
		}
	}
}
