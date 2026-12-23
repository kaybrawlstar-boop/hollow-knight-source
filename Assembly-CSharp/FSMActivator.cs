// Decompiled with JetBrains decompiler
// Type: FSMActivator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class FSMActivator : MonoBehaviour
{
  [HideInInspector]
  public bool activateStaggered = true;
  private PlayMakerFSM[] fsms;
  private tk2dSpriteAnimator spriteAnim;
  private bool activated;

  private void Awake()
  {
    this.fsms = this.GetComponents<PlayMakerFSM>();
    this.spriteAnim = this.GetComponent<tk2dSpriteAnimator>();
  }

  public void Activate()
  {
    if (this.activateStaggered)
    {
      this.StartCoroutine((IEnumerator) this.ActivateStaggered());
    }
    else
    {
      if (this.activated)
        return;
      if (this.fsms.Length != 0)
      {
        for (int index = 0; index < this.fsms.Length; ++index)
          this.fsms[index].enabled = true;
      }
      if ((Object) this.spriteAnim != (Object) null)
        this.spriteAnim.Play();
      this.activated = true;
    }
  }

  public IEnumerator ActivateStaggered()
  {
    if (!this.activated)
    {
      if (this.fsms.Length != 0)
      {
        this.activated = true;
        for (int i = 0; i < this.fsms.Length; ++i)
        {
          this.fsms[i].enabled = true;
          yield return (object) null;
        }
      }
      if ((Object) this.spriteAnim != (Object) null)
      {
        this.activated = true;
        this.spriteAnim.Play();
      }
    }
  }

  public void Deactivate()
  {
    if (!this.activated || this.fsms.Length == 0)
      return;
    for (int index = 0; index < this.fsms.Length; ++index)
      this.fsms[index].enabled = false;
  }

  public IEnumerator DeactivateStaggered()
  {
    if (this.activated && this.fsms.Length != 0)
    {
      for (int i = 0; i < this.fsms.Length; ++i)
      {
        this.fsms[i].enabled = false;
        yield return (object) null;
      }
    }
  }
}
