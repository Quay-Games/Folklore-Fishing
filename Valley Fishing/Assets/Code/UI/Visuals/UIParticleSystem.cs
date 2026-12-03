using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIParticleSystem : MonoBehaviour
{
	[SerializeField] private GameObject[] particleObjects;
	[SerializeField] private Vector2 particleCount;
	[SerializeField] private Vector2 particleSpeed;
	[SerializeField] private Vector2 rotationSpeed;
	[SerializeField] private Vector2 startSize;
	[SerializeField] private Vector2 lifetime;
	[SerializeField] private float gravity;
	[SerializeField] private AnimationCurve sizeOverTime;

	private float ParticlesToSpawn;
	private List<int> ParticleTypes = new();
	private List<RectTransform> ParticleRects = new List<RectTransform>();
	private List<Vector2> ParticleDirections = new();
	private List<Vector2> ParticleVelocities = new();
	private List<float> ParticleSpeeds = new();
	private List<float> RotationSpeeds = new();
	private List<float> ParticleLifetimes = new();
	private List<float> StartSizes = new();

	private void OnEnable() {
		Fire();
	}

	private void OnDestroy() {
		for (int i = 0; i < this.ParticleRects.Count; i++) {
			Destroy(this.ParticleRects[0].gameObject);
			this.ParticleRects.RemoveAt(0);
		}
	}

	[ContextMenu("Fire")]
	public void Fire() {
		this.ParticlesToSpawn = Random.Range((int)particleCount.x, (int)particleCount.y);
		for (int i = 0; i < this.ParticlesToSpawn; i++) {
			this.ParticleTypes.Add(Random.Range(0, this.particleObjects.Length));
			this.ParticleLifetimes.Add(Random.Range(lifetime.x, lifetime.y));
			this.ParticleDirections.Add(new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)));
			this.ParticleSpeeds.Add(Random.Range(particleSpeed.x, particleSpeed.y));
			int multiplier = Random.Range(0, 1);
			if (multiplier == 0) {
				multiplier -= 1;
			}
			this.RotationSpeeds.Add(Random.Range(rotationSpeed.x, rotationSpeed.y) * multiplier);
			this.StartSizes.Add(Random.Range(startSize.x, startSize.y));
			this.ParticleVelocities.Add(Vector2.zero);
		}
		StartCoroutine(StartFire());
	}

	private IEnumerator StartFire() {
		float currentTime = 0;
		for (int i = 0; i < this.ParticlesToSpawn; i++) {
			GameObject particle = Instantiate(particleObjects[ParticleTypes[i]], transform.position, Quaternion.identity);
			RectTransform rect = particle.GetComponent<RectTransform>();
			this.ParticleRects.Add(rect);
			this.ParticleRects[i].parent = transform;
			this.ParticleRects[i].sizeDelta = Vector3.zero;
			this.ParticleRects[i].localScale = new Vector3(this.StartSizes[i], this.StartSizes[i], this.StartSizes[i]);
		}
		while (this.ParticleRects.Count > 0) {
			for (int i = 0; i < this.ParticleRects.Count; i++) {
				if (this.ParticleLifetimes[i] <= currentTime) {
					Destroy(this.ParticleRects[i].gameObject);
					ParticleRects.RemoveAt(i);
					ParticleDirections.RemoveAt(i);
					ParticleVelocities.RemoveAt(i);
					ParticleSpeeds.RemoveAt(i);
					ParticleLifetimes.RemoveAt(i);
					RotationSpeeds.RemoveAt(i);
					ParticleTypes.RemoveAt(i);
					StartSizes.RemoveAt(i);
					continue;
				}
				Vector3 direction = new Vector3(this.ParticleDirections[i].x, this.ParticleDirections[i].y);
				if (currentTime > this.ParticleLifetimes[i] / 2) {
					this.ParticleVelocities[i] = new Vector2( this.ParticleVelocities[i].x, this.ParticleVelocities[i].y - gravity * Time.deltaTime);
				}
				Vector3 velocity = direction * this.ParticleSpeeds[i];
				velocity.y += this.ParticleVelocities[i].y;
				this.ParticleRects[i].localPosition += velocity * Time.deltaTime;
				this.ParticleRects[i].Rotate(0, 0, RotationSpeeds[i] * Time.deltaTime);
				float normalizedTime = Mathf.Clamp01(currentTime / this.ParticleLifetimes[i]);
				float scale = sizeOverTime.Evaluate(normalizedTime);
				this.ParticleRects[i].localScale = Vector3.one * this.StartSizes[i] * scale;				
			}
			currentTime += Time.deltaTime;
			yield return null;
		}
	}
}
