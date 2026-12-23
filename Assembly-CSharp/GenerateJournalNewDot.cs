// Decompiled with JetBrains decompiler
// Type: GenerateJournalNewDot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GenerateJournalNewDot : MonoBehaviour
{
  public GameObject newDotObject;

  private void Start()
  {
    GameObject gameObject = Object.Instantiate<GameObject>(this.newDotObject);
    gameObject.transform.parent = this.transform;
    gameObject.transform.localPosition = new Vector3(-0.65f, 0.0f, -0.0001f);
    gameObject.SetActive(false);
  }
}
