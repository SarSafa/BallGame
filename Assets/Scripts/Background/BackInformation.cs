using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BackdroundsInfo")]
public class BackgroundInformation : ScriptableObject
{
    public List<BackgroundsDetail> Backgrounds = new List<BackgroundsDetail>();

    public BackgroundsDetail GetBackgroundByName(string BackName)
    {
        return Backgrounds.Find(item => item.BackgroundName == BackName);
    }
}

[System.Serializable]
public class BackgroundsDetail
{
    public string BackgroundName;
    public GameObject BackgroundPrefab;
    public bool IsSelected;
    public bool IsBought;
    public int BackgroundPrice;
}
