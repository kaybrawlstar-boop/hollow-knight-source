// Decompiled with JetBrains decompiler
// Type: RandomScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class RandomScale : MonoBehaviour, IExternalDebris
{
  public float minScale;
  public float maxScale;
  public bool scaleOnEnable;
  private bool didScale;

  private void Start()
  {
    if (this.didScale)
      return;
    this.ApplyScale();
  }

  private void OnEnable()
  {
    if (!this.scaleOnEnable)
      return;
    this.ApplyScale();
  }

  private void ApplyScale()
  {
    this.transform.localScale = Vector3.one * Random.Range(this.minScale, this.maxScale);
    this.didScale = true;
  }

  void IExternalDebris.InitExternalDebris() => this.ApplyScale();
}
