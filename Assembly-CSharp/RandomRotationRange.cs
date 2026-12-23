// Decompiled with JetBrains decompiler
// Type: RandomRotationRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RandomRotationRange : MonoBehaviour
{
  public float min;
  public float max;

  private void Start() => this.RandomRotate();

  private void OnEnable() => this.RandomRotate();

  private void RandomRotate()
  {
    this.transform.localEulerAngles = new Vector3(this.transform.rotation.x, this.transform.rotation.y, Random.Range(this.min, this.max));
  }
}
