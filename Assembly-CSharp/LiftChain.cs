// Decompiled with JetBrains decompiler
// Type: LiftChain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[DisallowMultipleComponent]
public class LiftChain : MonoBehaviour
{
  private tk2dSpriteAnimator[] spriteAnimators;
  private int currentDirection;

  protected void Awake()
  {
    this.spriteAnimators = this.GetComponentsInChildren<tk2dSpriteAnimator>();
    this.currentDirection = 0;
  }

  public void GoDown()
  {
    Debug.LogFormat((Object) this, "Chain {0} going down.", (object) this.name);
    for (int index = 0; index < this.spriteAnimators.Length; ++index)
    {
      tk2dSpriteAnimator spriteAnimator = this.spriteAnimators[index];
      spriteAnimator.Resume();
      if (this.currentDirection != -1)
        spriteAnimator.Play("Chain Down");
    }
    this.currentDirection = -1;
  }

  public void GoUp()
  {
    Debug.LogFormat((Object) this, "Chain {0} going up.", (object) this.name);
    for (int index = 0; index < this.spriteAnimators.Length; ++index)
    {
      tk2dSpriteAnimator spriteAnimator = this.spriteAnimators[index];
      spriteAnimator.Resume();
      if (this.currentDirection != 1)
        spriteAnimator.Play("Chain Up");
    }
    this.currentDirection = 1;
  }

  public void Stop()
  {
    Debug.LogFormat((Object) this, "Chain {0} stopping.", (object) this.name);
    for (int index = 0; index < this.spriteAnimators.Length; ++index)
      this.spriteAnimators[index].Pause();
  }
}
