using UnityEngine;
using UnityEngine.UI;

public class KeyboardReelTutorial : GameUIItem {
	[SerializeField] private UIType buttonType;
	[SerializeField] private Color offColour;
	[SerializeField] private Color onColour;
	[SerializeField] private Image leftKey;
	[SerializeField] private Image rightKey;
	[SerializeField] private float keySpeed;

	public override UIType ButtonType { get => buttonType; set => throw new System.NotImplementedException(); }
	private float CurrentKeyTime { get; set; }

	public void Update() {
		this.CurrentKeyTime += Time.deltaTime;
		if(this.CurrentKeyTime > keySpeed) {
			if (leftKey.color == onColour) {
				leftKey.color = offColour;
			} else {
				leftKey.color = onColour;
			}
			if (rightKey.color == onColour) {
				rightKey.color = offColour;
			}
			else {
				rightKey.color = onColour;
			}
			this.CurrentKeyTime= 0;
		}
	}
}
