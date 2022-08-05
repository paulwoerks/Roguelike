using Sirenix.OdinInspector;

#region Info:
// Author:  Paul Woerner
// * Unity Official: 'Chop Chop': https://youtu.be/WLDgtRNK2VE
#endregion

///<summary>Acts as base of SO's to add a description field to them.</summary>
public class SO : SerializableSO
{
#if UNITY_EDITOR
    public bool showNotes = false;

    [ShowIf("@showNotes")]
    [Title("Notes", bold: false)]
    [HideLabel]
    [MultiLineProperty(3)]
#endif
    public string notes;

    public string GetNotes()
    {
        return notes;
    }
}
