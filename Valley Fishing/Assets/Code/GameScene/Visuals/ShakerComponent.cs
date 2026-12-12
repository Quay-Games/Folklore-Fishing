using UnityEngine;

public class ShakerComponent : MonoBehaviour {
	#region Serialized Fields

	[Header("Horizontal Shake")]
	[SerializeField] private Vector2 shakeWidth = new Vector2(0.1f, 0.5f);
	[SerializeField] private Vector2 shakeXTime = new Vector2(0.2f, 0.5f);
	[SerializeField] private AnimationCurve shakeXCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	[Header("Vertical Shake")]
	[SerializeField] private Vector2 shakeHeight = new Vector2(0.1f, 0.5f);
	[SerializeField] private Vector2 shakeYTime = new Vector2(0.2f, 0.5f);
	[SerializeField] private AnimationCurve shakeYCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	[Header("Rotation Shake")]
	[SerializeField] private Vector2 shakeRotation = new Vector2(1f, 5f);
	[SerializeField] private Vector2 shakeRotationTime = new Vector2(0.2f, 0.5f);
	[SerializeField] private AnimationCurve shakeRotationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	#endregion

	#region Properties

	private Vector3 InitialPos { get; set; }
	private float ShakeXDistance { get; set; }
	private float ShakeYDistance { get; set; }
	private float ShakeRotationAngle { get; set; }
	private float ShakeXDuration { get; set; }
	private float ShakeYDuration { get; set; }
	private float ShakeRotationDuration { get; set; }
	private float TargetXOffset { get; set; }
	private float TargetYOffset { get; set; }
	private float TargetRotation { get; set; }
	private float StartX { get; set; }
	private float StartY { get; set; }
	private float StartRotation { get; set; }
	private float CurrentXTime { get; set; }
	private float CurrentYTime { get; set; }
	private float CurrentRotationTime { get; set; }
	private float InitialRotation { get; set; }
	private Camera LevelCamera =>	GameManager.Instance.LevelController.LevelCamera;

	#endregion

	public void Start() {
		InitialPos = transform.position;
		InitialRotation = transform.eulerAngles.z;

		StartXShake();
		StartYShake();
		StartRotationShake();
	}

	private void StartXShake() {
		StartX = transform.position.x;
		TargetXOffset = Random.Range(shakeWidth.x, shakeWidth.y);

		if (transform.position.x > InitialPos.x)
			TargetXOffset = -TargetXOffset;

		ShakeXDistance = Mathf.Abs(TargetXOffset);
		TargetXOffset += InitialPos.x;

		ShakeXDuration = Random.Range(shakeXTime.x, shakeXTime.y);
		CurrentXTime = 0f;
	}

	private void StartYShake() {
		StartY = transform.position.y;
		TargetYOffset = Random.Range(shakeHeight.x, shakeHeight.y);

		if (transform.position.y > InitialPos.y)
			TargetYOffset = -TargetYOffset;

		ShakeYDistance = Mathf.Abs(TargetYOffset);
		TargetYOffset += InitialPos.y;

		ShakeYDuration = Random.Range(shakeYTime.x, shakeYTime.y);
		CurrentYTime = 0f;
	}

	private void StartRotationShake() {
		StartRotation = transform.eulerAngles.z;

		TargetRotation = Random.Range(shakeRotation.x, shakeRotation.y);

		if (Mathf.DeltaAngle(InitialRotation, StartRotation) > 0f)
			TargetRotation = -TargetRotation;

		ShakeRotationAngle = Mathf.Abs(TargetRotation);
		TargetRotation += InitialRotation;

		ShakeRotationDuration = Random.Range(shakeRotationTime.x, shakeRotationTime.y);
		CurrentRotationTime = 0f;
	}

	private void Update() {
		UpdateXShake();
		UpdateYShake();
		UpdateRotationShake();
	}

	private void UpdateXShake() {
		CurrentXTime += Time.deltaTime;

		float t = Mathf.Clamp01(CurrentXTime / ShakeXDuration);
		float easedT = shakeXCurve.Evaluate(t);

		float x = Mathf.Lerp(StartX, TargetXOffset, easedT);

		transform.position = new Vector3(
			x,
			transform.position.y,
			transform.position.z
		);

		if (t >= 1f)
			StartXShake();
	}

	private void UpdateYShake() {
		CurrentYTime += Time.deltaTime;

		float t = Mathf.Clamp01(CurrentYTime / ShakeYDuration);
		float easedT = shakeYCurve.Evaluate(t);

		float y = Mathf.Lerp(StartY, TargetYOffset, easedT);

		transform.position = new Vector3(
			transform.position.x,
			y,
			transform.position.z
		);

		if (t >= 1f)
			StartYShake();
	}

	private void UpdateRotationShake() {
		CurrentRotationTime += Time.deltaTime;

		float t = Mathf.Clamp01(CurrentRotationTime / ShakeRotationDuration);
		float easedT = shakeRotationCurve.Evaluate(t);

		float rotation = Mathf.LerpAngle(
			StartRotation,
			TargetRotation,
			easedT
		);

		transform.rotation = Quaternion.Euler(
			transform.eulerAngles.x,
			transform.eulerAngles.y,
			rotation
		);

		if (t >= 1f)
			StartRotationShake();
	}
}