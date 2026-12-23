// Decompiled with JetBrains decompiler
// Type: RemapTK2DSpriteAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class RemapTK2DSpriteAnimator : MonoBehaviour
{
  public tk2dSpriteAnimator sourceAnimator;
  public tk2dSpriteAnimator targetAnimator;
  public bool syncFrames = true;
  public List<RemapTK2DSpriteAnimator.AnimationRemap> animationsList = new List<RemapTK2DSpriteAnimator.AnimationRemap>();
  private Dictionary<string, string> animations = new Dictionary<string, string>();
  private bool shouldAnimate;
  private string lastSourceClip;

  private void Start()
  {
    if ((bool) (UnityEngine.Object) this.sourceAnimator && (bool) (UnityEngine.Object) this.targetAnimator)
      this.shouldAnimate = true;
    foreach (RemapTK2DSpriteAnimator.AnimationRemap animations in this.animationsList)
      this.animations[animations.sourceClip] = animations.targetClip;
  }

  private void Update()
  {
    if (!this.shouldAnimate)
      return;
    string name = this.sourceAnimator.CurrentClip.name;
    if (!(name != this.lastSourceClip))
      return;
    this.lastSourceClip = name;
    if (!this.animations.ContainsKey(name))
      return;
    this.targetAnimator.PlayFromFrame(this.animations[name], this.syncFrames ? this.sourceAnimator.CurrentFrame : 0);
  }

  [Serializable]
  public struct AnimationRemap
  {
    public string sourceClip;
    public string targetClip;
  }
}
