// Decompiled with JetBrains decompiler
// Type: GeneratePortraitFrame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class GeneratePortraitFrame : MonoBehaviour
{
  public GameObject frameObject;

  private void Start()
  {
    GameObject gameObject1 = this.transform.parent.gameObject;
    GameObject gameObject2 = Object.Instantiate<GameObject>(this.frameObject);
    gameObject2.transform.parent = gameObject1.transform;
    gameObject2.transform.localPosition = new Vector3(this.transform.localPosition.x, this.transform.localPosition.y, this.transform.localPosition.z - 0.0001f);
    gameObject2.transform.localScale = new Vector3(1f, 1f, 1f);
    gameObject2.SetActive(false);
  }
}
