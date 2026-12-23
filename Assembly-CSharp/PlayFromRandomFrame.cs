// Decompiled with JetBrains decompiler
// Type: PlayFromRandomFrame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[RequireComponent(typeof (tk2dSpriteAnimator))]
public class PlayFromRandomFrame : MonoBehaviour
{
  [Tooltip("Number of frames in animation.")]
  public int frameCount;
  private tk2dSpriteAnimator animator;

  private void Start()
  {
    int frame = Random.Range(0, this.frameCount);
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    this.animator.PlayFromFrame(frame);
  }
}
