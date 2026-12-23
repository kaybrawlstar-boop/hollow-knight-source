// Decompiled with JetBrains decompiler
// Type: TriggerActivateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class TriggerActivateComponent : MonoBehaviour
{
  public MonoBehaviour component;
  public float disableTime = 1f;
  private Coroutine disableTimer;

  private void Start()
  {
    this.disableTimer = this.StartCoroutine((IEnumerator) this.DisableTimer());
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if ((bool) (Object) this.component)
      this.component.enabled = true;
    if (this.disableTimer == null)
      return;
    this.StopCoroutine(this.disableTimer);
    this.disableTimer = (Coroutine) null;
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (this.disableTimer != null)
      this.StopCoroutine(this.disableTimer);
    this.disableTimer = this.StartCoroutine((IEnumerator) this.DisableTimer());
  }

  private IEnumerator DisableTimer()
  {
    while ((bool) (Object) HeroController.instance && !HeroController.instance.isHeroInPosition)
      yield return (object) null;
    yield return (object) new WaitForSeconds(this.disableTime);
    if ((bool) (Object) this.component)
      this.component.enabled = false;
  }
}
