using System.Collections;
using UnityEngine;

public class CameraSpriteFit : MonoBehaviour {
	public enum HorizontalAnchor {
		Left,
		Center,
		Right
	}

	public enum VerticalAnchor {
		Top,
		Center,
		Bottom
	}

	public enum ScalingMode {
		Stretch,
		FitWidth,
		FitHeight
	}

	#region Serialized Fields

	[Header("Sprite")]
	[SerializeField] private SpriteRenderer spriteRenderer;
	[SerializeField] private float padding = 0.1f;

	[Header("Start Anchor")]
	[SerializeField] private HorizontalAnchor startHorizontalAnchor;
	[SerializeField] private VerticalAnchor startVerticalAnchor;

	[Header("Final Anchor")]
	[SerializeField] private HorizontalAnchor endHorizontalAnchor;
	[SerializeField] private VerticalAnchor endVerticalAnchor;

	[Header("Scaling")]
	[SerializeField] private ScalingMode scalingMode;

	[Header("Movement")]
	[SerializeField] private float moveInTime = 1f;
	[SerializeField] private AnimationCurve moveInCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	#endregion

	#region Properties

	private Camera LevelCamera => GameManager.Instance.LevelController.LevelCamera;

	private float PlaneWidth { get; set; }
	private float PlaneHeight { get; set; }

	private Bounds Bounds => spriteRenderer.bounds;

	private float CameraHeight => LevelCamera.orthographicSize * 2f;
	private float CameraWidth => this.CameraHeight * LevelCamera.aspect;

	private float CameraLeft => LevelCamera.transform.position.x - this.CameraWidth / 2f;
	private float CameraRight => LevelCamera.transform.position.x + this.CameraWidth / 2f;
	private float CameraTop => LevelCamera.transform.position.y + this.CameraHeight / 2f;
	private float CameraBottom => LevelCamera.transform.position.y - this.CameraHeight / 2f;

	private float CenterX => LevelCamera.transform.position.x;
	private float CenterY => LevelCamera.transform.position.y;

	private float PaddingX => this.CameraWidth * padding / 8f;
	private float PaddingY => this.CameraHeight * padding / 8f;

	#endregion



	#region Unity Methods

	private void Start() {
		FitCamera();
	}

	#endregion



	#region Camera Fitting

	[ContextMenu("Fit Camera")]
	public void FitCamera() {
		StopAllCoroutines();
		if (spriteRenderer == null) {
			spriteRenderer = GetComponent<SpriteRenderer>();
		}
		if (spriteRenderer.sprite == null) {
			return;
		}
		float height = this.CameraHeight;
		float width = this.CameraWidth;
		PlaneWidth = width * (1f + padding);
		PlaneHeight = height * (1f + padding);
		Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
		float scaleX = PlaneWidth / spriteSize.x;
		float scaleY = PlaneHeight / spriteSize.y;
		switch (scalingMode) {
			case ScalingMode.Stretch:
				transform.localScale = new Vector3(scaleX, scaleY, transform.localScale.z);
				break;
			case ScalingMode.FitWidth:
				transform.localScale = new Vector3(scaleX, scaleX, transform.localScale.z);
				break;
			case ScalingMode.FitHeight:
				transform.localScale = new Vector3(scaleY, scaleY, transform.localScale.z);
				break;
		}

		Vector3 pivotOffset = transform.position - this.Bounds.center;

		SetAnchorPosition(startHorizontalAnchor, startVerticalAnchor, pivotOffset);

		if (moveInTime > 0f) {
			StartCoroutine(MoveIn(pivotOffset));
		}
		else {
			SetAnchorPosition(endHorizontalAnchor, endVerticalAnchor, pivotOffset);
		}
	}

	#endregion

	#region Movement

	private IEnumerator MoveIn(Vector3 pivotOffset) {
		Vector2 endPoint = GetAnchorPoint(endHorizontalAnchor, endVerticalAnchor);

		Vector3 targetPos = new Vector3(endPoint.x + pivotOffset.x, endPoint.y + pivotOffset.y, transform.position.z);
		Vector3 startPos = transform.position;

		float elapsedTime = 0f;

		while (elapsedTime < moveInTime) {
			float t = elapsedTime / moveInTime;
			float easedT = moveInCurve.Evaluate(t);
			transform.position = Vector3.LerpUnclamped(startPos, targetPos, easedT);
			elapsedTime += Time.deltaTime;
			yield return null;
		}

		transform.position = targetPos;
	}

	private void SetAnchorPosition(HorizontalAnchor horizontalAnchor, VerticalAnchor verticalAnchor, Vector3 pivotOffset) {
		Vector2 anchorPoint = GetAnchorPoint(horizontalAnchor, verticalAnchor);

		transform.position = new Vector3(anchorPoint.x + pivotOffset.x, anchorPoint.y + pivotOffset.y, transform.position.z);
	}

	#endregion

	#region Anchoring

	private Vector2 GetAnchorPoint(HorizontalAnchor horizontalAnchor, VerticalAnchor verticalAnchor) {
		Vector2 anchorPoint = Vector2.zero;

		switch (horizontalAnchor) {
			case HorizontalAnchor.Left:
				anchorPoint.x = this.CameraLeft + this.Bounds.extents.x - this.PaddingX;
				break;
			case HorizontalAnchor.Center:
				anchorPoint.x = this.CenterX;
				break;
			case HorizontalAnchor.Right:
				anchorPoint.x = this.CameraRight - this.Bounds.extents.x + this.PaddingX;
				break;
			default:
				anchorPoint.x = this.CenterX;
				break;
		}

		switch (verticalAnchor) {
			case VerticalAnchor.Top:
				anchorPoint.y = this.CameraTop - this.Bounds.extents.y + this.PaddingY;
				break;
			case VerticalAnchor.Center:
				anchorPoint.y = this.CenterY;
				break;
			case VerticalAnchor.Bottom:
				anchorPoint.y = this.CameraBottom + this.Bounds.extents.y - this.PaddingY;
				break;
			default:
				anchorPoint.y = this.CenterY;
				break;
		}

		return anchorPoint;
	}

	#endregion
}