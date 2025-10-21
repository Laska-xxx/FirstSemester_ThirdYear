using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;

public enum AudioType
{
    Dangerous,
    Friendly,
    Neutral
}

[CreateAssetMenu(fileName = "AudioDataSO", menuName = "SO/AudioDataSO")]
public class AudioDataSO : ScriptableObject
{
    [SerializeField] public string Id;
    [SerializeField] public AudioType Type;
    [SerializeField] public List<AudioData> DangerousAudioDatas;
    [SerializeField] public List<AudioData> FriendlyAudioDatas;
    [SerializeField] public List<AudioData> NeutralAudioDatas;
    [TextArea(5, 20)]
    [SerializeField] public string Description;
}

[Serializable] 
public class AudioData
{
    [SerializeField] public AudioClip AudioClip;
    [Range(0, 1)]
    [field:SerializeField] public float Volume;
}

[CustomEditor(typeof(AudioDataSO))]
[CanEditMultipleObjects]
public class AudioDataCostomEditor : Editor
{
    private SerializedProperty _idProperty;
    private SerializedProperty _typeProperty;
    private SerializedProperty _dangerousAudioDatasProperty;
    private SerializedProperty _friendlyAudioDatasProperty;
    private SerializedProperty _neutralAudioDatasProperty;
    private SerializedProperty _descriptionProperty;

    private bool _showDescription;
    private bool _showAudioDatas;

    private void OnEnable()
    {
        _idProperty = serializedObject.FindProperty("Id");
        _typeProperty = serializedObject.FindProperty("Type");
        _dangerousAudioDatasProperty = serializedObject.FindProperty("DangerousAudioDatas");
        _friendlyAudioDatasProperty = serializedObject.FindProperty("FriendlyAudioDatas");
        _neutralAudioDatasProperty = serializedObject.FindProperty("NeutralAudioDatas");
        _descriptionProperty = serializedObject.FindProperty("Description");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(_idProperty);
        EditorGUILayout.PropertyField(_typeProperty);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Show audio datas"))
        {
            _showAudioDatas = true;
        }
        if (GUILayout.Button("Show description"))
        {
            _showDescription = true;
        }
        if (GUILayout.Button("Hide all"))
        {
            _showAudioDatas = false;
            _showDescription = false;
        }
        EditorGUILayout.EndHorizontal();
        if (_showAudioDatas)
        {
            EditorGUILayout.LabelField(CurAudioDatas().name);
            EditorGUILayout.PropertyField(CurAudioDatas(), new GUIContent());
        }
        if (_showDescription)
        {
            EditorGUILayout.LabelField("Description");
            EditorGUILayout.PropertyField(_descriptionProperty, new GUIContent());
        }
        serializedObject.ApplyModifiedProperties();
    }
    private SerializedProperty CurAudioDatas()
    {
        AudioType currentType = (AudioType)_typeProperty.enumValueIndex;
        switch (currentType)
        {
            case AudioType.Dangerous:
                {
                    return _dangerousAudioDatasProperty;
                }
            case AudioType.Friendly:
                {
                    return _friendlyAudioDatasProperty;
                }
            case AudioType.Neutral:
                {
                    return _neutralAudioDatasProperty;
                }
            default:
                {
                    return _dangerousAudioDatasProperty;
                }
        }
    }
}