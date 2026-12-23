// Decompiled with JetBrains decompiler
// Type: UIAnimationEvents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class UIAnimationEvents : MonoBehaviour
{
  public Animator animator;
  private UIManager ui;

  public void OnEnable()
  {
    if (!((Object) this.ui == (Object) null))
      return;
    GameObject gameObjectWithTag = GameObject.FindGameObjectWithTag("UIManager");
    if ((Object) gameObjectWithTag != (Object) null)
      this.ui = gameObjectWithTag.GetComponent<UIManager>();
    else
      Debug.LogError((object) (this.name + " could not find a UI Manager in this scene"));
  }

  public void OnDisable()
  {
  }

  private void AnimateIn()
  {
    Debug.Log((object) (this.name + " animate in called."));
    this.animator.ResetTrigger("hide");
    this.animator.SetTrigger("show");
  }

  private void AnimateOut()
  {
    Debug.Log((object) (this.name + " animate out called."));
    this.animator.ResetTrigger("show");
    this.animator.SetTrigger("hide");
  }
}
