// Decompiled with JetBrains decompiler
// Type: CreditsHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CreditsHelper : MonoBehaviour
{
  public CreditsHelper.CreditsType creditsType;
  public Animator creditsAnimator;
  public CutsceneHelper cutSceneHelper;

  private void Start()
  {
    if (this.creditsType == CreditsHelper.CreditsType.MenuCredits)
    {
      this.Invoke("BeginCredits", 0.0f);
    }
    else
    {
      this.Invoke("BeginCredits", 4f);
      GameObject gameObject = GameObject.Find("Knight");
      if (!(bool) (Object) gameObject)
        return;
      Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
      if (!(bool) (Object) component)
        return;
      component.gravityScale = 0.0f;
      component.velocity = Vector2.zero;
    }
  }

  private void BeginCredits() => this.creditsAnimator.SetTrigger(nameof (BeginCredits));

  public void ShouldStopHere()
  {
    if (this.creditsType == CreditsHelper.CreditsType.MenuCredits)
      this.StartCoroutine((IEnumerator) this.cutSceneHelper.SkipCutscene());
    else
      this.creditsAnimator.SetTrigger("ShowThanks");
  }

  public enum CreditsType
  {
    EndCredits,
    MenuCredits,
  }
}
