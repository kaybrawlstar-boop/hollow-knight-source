// Decompiled with JetBrains decompiler
// Type: Explosion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Explosion : MonoBehaviour
{
  public AnimationCurve animationCurve;
  public float duration;

  private void OnEnable() => this.StartCoroutine((IEnumerator) this.Shrink());

  private IEnumerator Shrink()
  {
    this.transform.localScale = Vector3.one;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) this.duration)
    {
      float num = 1f - this.animationCurve.Evaluate(elapsed / this.duration);
      this.transform.localScale = new Vector3(num, num, num);
      elapsed += Time.deltaTime;
      yield return (object) 0;
    }
    this.gameObject.Recycle();
  }
}
