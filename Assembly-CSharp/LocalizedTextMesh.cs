// Decompiled with JetBrains decompiler
// Type: LocalizedTextMesh
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (TextMesh))]
public class LocalizedTextMesh : MonoBehaviour
{
  public string keyValue;

  public void Awake() => this.LocalizeTextMesh(this.keyValue);

  public void LocalizeTextMesh(string keyValue)
  {
    if (keyValue == null)
      Debug.LogError((object) $"Please set the KeyValue that should be used for this TextMesh ({this.name})");
    else
      this.gameObject.GetComponent<TextMesh>().text = Language.Language.Get(keyValue);
  }
}
