using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "New Dialogue/Dialogue")]
public class DialogueSettings : ScriptableObject
{

    [Header("Settings")]
    [SerializeField] private GameObject actor;

    [Header("Dialogue")]
    [SerializeField] public Sprite speakerSprite;
    [SerializeField] public string sentence;

    public List<Sentences> dialogues = new List<Sentences>();

}

[System.Serializable]
public class Sentences
{
    [SerializeField] public string actorName;
    [SerializeField] public Sprite profile;
    [SerializeField] public Languages sentence;

}

[System.Serializable]
public class Languages
{
    [SerializeField] public string portuguese;
    [SerializeField] public string english;
    [SerializeField] public string spanish;
}

#if UNITY_EDITOR
[CustomEditor(typeof(DialogueSettings))]
public class BuilderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DialogueSettings ds = (DialogueSettings)target;

        Languages l = new Languages();
        l.portuguese = ds.sentence;

        Sentences s = new Sentences();
        s.profile = ds.speakerSprite;
        s.sentence = l;

        if(GUILayout.Button("Create Dialogue"))
        {
            if(ds.sentence != "")
            {
               ds.dialogues.Add(s);

                ds.speakerSprite = null;
                ds.sentence = "";
            }
        }
    }
}
#endif


