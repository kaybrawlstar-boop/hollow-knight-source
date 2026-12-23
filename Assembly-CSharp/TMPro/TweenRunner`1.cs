// Decompiled with JetBrains decompiler
// Type: TMPro.TweenRunner`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace TMPro;

internal class TweenRunner<T> where T : struct, ITweenValue
{
  protected MonoBehaviour m_CoroutineContainer;
  protected IEnumerator m_Tween;

  private static IEnumerator Start(T tweenInfo)
  {
    if (tweenInfo.ValidTarget())
    {
      float elapsedTime = 0.0f;
      while ((double) elapsedTime < (double) tweenInfo.duration)
      {
        elapsedTime += tweenInfo.ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
        tweenInfo.TweenValue(Mathf.Clamp01(elapsedTime / tweenInfo.duration));
        yield return (object) null;
      }
      tweenInfo.TweenValue(1f);
    }
  }

  public void Init(MonoBehaviour coroutineContainer)
  {
    this.m_CoroutineContainer = coroutineContainer;
  }

  public void StartTween(T info)
  {
    if ((Object) this.m_CoroutineContainer == (Object) null)
    {
      Debug.LogWarning((object) "Coroutine container not configured... did you forget to call Init?");
    }
    else
    {
      this.StopTween();
      if (!this.m_CoroutineContainer.gameObject.activeInHierarchy)
      {
        info.TweenValue(1f);
      }
      else
      {
        this.m_Tween = TweenRunner<T>.Start(info);
        this.m_CoroutineContainer.StartCoroutine((IEnumerator) this.m_Tween);
      }
    }
  }

  public void StopTween()
  {
    if (this.m_Tween == null)
      return;
    this.m_CoroutineContainer.StopCoroutine((IEnumerator) this.m_Tween);
    this.m_Tween = (IEnumerator) null;
  }
}
