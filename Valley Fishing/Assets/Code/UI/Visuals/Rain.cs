using UnityEngine;

public class Rain : GameUIItem {
	[SerializeField] private UIType buttonType;
	public override UIType ButtonType { get => buttonType; set => throw new System.NotImplementedException(); }

}
