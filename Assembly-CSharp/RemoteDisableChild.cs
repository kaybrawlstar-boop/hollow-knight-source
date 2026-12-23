// Decompiled with JetBrains decompiler
// Type: RemoteDisableChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RemoteDisableChild : MonoBehaviour
{
  public GameObject child;

  public void RemoteDisableObject() => this.child.SetActive(false);

  public void RemoteEnableObject() => this.child.SetActive(true);
}
