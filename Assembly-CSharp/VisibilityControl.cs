// Decompiled with JetBrains decompiler
// Type: VisibilityControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class VisibilityControl : MonoBehaviour
{
  private Animator myAnimator;
  public VisibilityControl.ControlType controlType;

  private void Awake()
  {
    this.myAnimator = this.GetComponent<Animator>();
    if (!((Object) this.myAnimator == (Object) null))
      return;
    Debug.Log((object) "VisibilityControl: This UI object does not have an animator component attached. Attach an animator or remove the VisibilityControl component.");
  }

  public void Reveal()
  {
    if (this.controlType != VisibilityControl.ControlType.SHOW_AND_HIDE)
      return;
    this.myAnimator.ResetTrigger("hide");
    this.myAnimator.SetTrigger("show");
  }

  public void Hide()
  {
    this.myAnimator.ResetTrigger("show");
    this.myAnimator.SetTrigger("hide");
  }

  public enum ControlType
  {
    SHOW_AND_HIDE,
    HIDE_ONLY,
  }
}
