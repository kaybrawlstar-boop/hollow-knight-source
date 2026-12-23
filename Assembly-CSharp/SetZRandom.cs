// Decompiled with JetBrains decompiler
// Type: SetZRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SetZRandom : MonoBehaviour
{
  public float zMin;
  public float zMax;

  private void OnEnable()
  {
    this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, Random.Range(this.zMin, this.zMax));
  }
}
