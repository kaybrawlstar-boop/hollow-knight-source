// Decompiled with JetBrains decompiler
// Type: TMPro.FloatTween
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace TMPro;

internal struct FloatTween : ITweenValue
{
  private FloatTween.FloatTweenCallback m_Target;
  private float m_StartValue;
  private float m_TargetValue;
  private float m_Duration;
  private bool m_IgnoreTimeScale;

  public float startValue
  {
    get => this.m_StartValue;
    set => this.m_StartValue = value;
  }

  public float targetValue
  {
    get => this.m_TargetValue;
    set => this.m_TargetValue = value;
  }

  public float duration
  {
    get => this.m_Duration;
    set => this.m_Duration = value;
  }

  public bool ignoreTimeScale
  {
    get => this.m_IgnoreTimeScale;
    set => this.m_IgnoreTimeScale = value;
  }

  public void TweenValue(float floatPercentage)
  {
    if (!this.ValidTarget())
      return;
    this.m_Target.Invoke(Mathf.Lerp(this.m_StartValue, this.m_TargetValue, floatPercentage));
  }

  public void AddOnChangedCallback(UnityAction<float> callback)
  {
    if (this.m_Target == null)
      this.m_Target = new FloatTween.FloatTweenCallback();
    this.m_Target.AddListener(callback);
  }

  public bool GetIgnoreTimescale() => this.m_IgnoreTimeScale;

  public float GetDuration() => this.m_Duration;

  public bool ValidTarget() => this.m_Target != null;

  public class FloatTweenCallback : UnityEvent<float>
  {
  }
}
