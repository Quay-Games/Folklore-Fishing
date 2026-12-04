using System.Collections;
using UnityEngine;
[System.Serializable]
public abstract class BaseData
{
    public string NodeGuid;
    public Vector2 Position;
    public abstract IEnumerator Run();
}
