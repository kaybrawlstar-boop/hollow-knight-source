// Decompiled with JetBrains decompiler
// Type: tk2dUITweenItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/UI/tk2dUITweenItem")]
public class tk2dUITweenItem : tk2dUIBaseItemControl
{
  private Vector3 onUpScale;
  public Vector3 onDownScale = new Vector3(0.9f, 0.9f, 0.9f);
  public float tweenDuration = 0.1f;
  public bool canButtonBeHeldDown = true;
  [SerializeField]
  private bool useOnReleaseInsteadOfOnUp;
  private bool internalTweenInProgress;
  private Vector3 tweenTargetScale = Vector3.one;
  private Vector3 tweenStartingScale = Vector3.one;
  private float tweenTimeElapsed;

  public bool UseOnReleaseInsteadOfOnUp => this.useOnReleaseInsteadOfOnUp;

  private void Awake() => this.onUpScale = this.transform.localScale;

  private void OnEnable()
  {
    if ((bool) (UnityEngine.Object) this.uiItem)
    {
      this.uiItem.OnDown += new Action(this.ButtonDown);
      if (this.canButtonBeHeldDown)
      {
        if (this.useOnReleaseInsteadOfOnUp)
          this.uiItem.OnRelease += new Action(this.ButtonUp);
        else
          this.uiItem.OnUp += new Action(this.ButtonUp);
      }
    }
    this.internalTweenInProgress = false;
    this.tweenTimeElapsed = 0.0f;
    this.transform.localScale = this.onUpScale;
  }

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.uiItem)
      return;
    this.uiItem.OnDown -= new Action(this.ButtonDown);
    if (!this.canButtonBeHeldDown)
      return;
    if (this.useOnReleaseInsteadOfOnUp)
      this.uiItem.OnRelease -= new Action(this.ButtonUp);
    else
      this.uiItem.OnUp -= new Action(this.ButtonUp);
  }

  private void ButtonDown()
  {
    if ((double) this.tweenDuration <= 0.0)
    {
      this.transform.localScale = this.onDownScale;
    }
    else
    {
      this.transform.localScale = this.onUpScale;
      this.tweenTargetScale = this.onDownScale;
      this.tweenStartingScale = this.transform.localScale;
      if (this.internalTweenInProgress)
        return;
      this.StartCoroutine((IEnumerator) this.ScaleTween());
      this.internalTweenInProgress = true;
    }
  }

  private void ButtonUp()
  {
    if ((double) this.tweenDuration <= 0.0)
    {
      this.transform.localScale = this.onUpScale;
    }
    else
    {
      this.tweenTargetScale = this.onUpScale;
      this.tweenStartingScale = this.transform.localScale;
      if (this.internalTweenInProgress)
        return;
      this.StartCoroutine((IEnumerator) this.ScaleTween());
      this.internalTweenInProgress = true;
    }
  }

  private IEnumerator ScaleTween()
  {
    for (this.tweenTimeElapsed = 0.0f; (double) this.tweenTimeElapsed < (double) this.tweenDuration; this.tweenTimeElapsed += tk2dUITime.deltaTime)
    {
      this.transform.localScale = Vector3.Lerp(this.tweenStartingScale, this.tweenTargetScale, this.tweenTimeElapsed / this.tweenDuration);
      yield return (object) null;
    }
    this.transform.localScale = this.tweenTargetScale;
    this.internalTweenInProgress = false;
    if (!this.canButtonBeHeldDown)
    {
      if ((double) this.tweenDuration <= 0.0)
      {
        this.transform.localScale = this.onUpScale;
      }
      else
      {
        this.tweenTargetScale = this.onUpScale;
        this.tweenStartingScale = this.transform.localScale;
        this.StartCoroutine((IEnumerator) this.ScaleTween());
        this.internalTweenInProgress = true;
      }
    }
  }

  public void InternalSetUseOnReleaseInsteadOfOnUp(bool state)
  {
    this.useOnReleaseInsteadOfOnUp = state;
  }
}
