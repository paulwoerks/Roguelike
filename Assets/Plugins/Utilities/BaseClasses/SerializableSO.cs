using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

#region Info:
// Author:  Paul Woerner
// * Unity Official: 'Chop Chop': https://youtu.be/WLDgtRNK2VE
#endregion

///<summary>
///Makes Scriptable Objects serializable
///</summary>

public class SerializableSO : ScriptableObject
{
	[SerializeField, HideInInspector] private string _guid;
	public string Guid => _guid;

#if UNITY_EDITOR
	void OnValidate()
	{
		var path = AssetDatabase.GetAssetPath(this);
		_guid = AssetDatabase.AssetPathToGUID(path);
	}
#endif
}
