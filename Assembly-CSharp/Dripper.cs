// Decompiled with JetBrains decompiler
// Type: Dripper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Dripper : MonoBehaviour
{
  public GameObject spatterPrefab;
  private Coroutine routine;

  private void OnEnable()
  {
    if (!(bool) (Object) HeroController.instance || !(bool) (Object) this.spatterPrefab)
      return;
    this.routine = this.StartCoroutine((IEnumerator) this.Behaviour());
  }

  private void OnDisable()
  {
    if (this.routine == null)
      return;
    this.StopCoroutine(this.routine);
  }

  private IEnumerator Behaviour()
  {
    this.transform.SetParent(HeroController.instance.transform);
    this.transform.localPosition = new Vector3(0.0f, -0.5f, 0.01f);
    yield return (object) new WaitForSeconds(0.04f);
    WaitForSeconds frequency = new WaitForSeconds(0.025f);
    float elapsed = 0.0f;
    while ((double) elapsed <= 0.40000000596046448)
    {
      yield return (object) frequency;
      elapsed += 0.025f;
      FlingUtils.SpawnAndFling(new FlingUtils.Config()
      {
        Prefab = this.spatterPrefab,
        SpeedMin = 0.0f,
        SpeedMax = 1f,
        AmountMin = 1,
        AmountMax = 1,
        AngleMin = 90f,
        AngleMax = 90f,
        OriginVariationX = 0.5f,
        OriginVariationY = 0.8f
      }, this.transform, Vector3.zero);
    }
    this.routine = (Coroutine) null;
    this.gameObject.Recycle();
  }
}
