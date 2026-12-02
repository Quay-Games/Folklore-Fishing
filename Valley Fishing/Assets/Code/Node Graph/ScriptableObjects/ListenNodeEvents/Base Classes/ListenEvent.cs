using System;
using System.Collections;
using UnityEngine;

[System.Serializable]
public class ListenEvent : ScriptableObject {

	public virtual IEnumerator StartListening() {
		yield return null;
	}
}
