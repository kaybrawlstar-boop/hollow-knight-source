// Decompiled with JetBrains decompiler
// Type: InvAnimateUpAndDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvAnimateUpAndDown : MonoBehaviour
{
  public string upAnimation;
  public string downAnimation;
  public float upDelay;
  public int randomStartFrameSpriteMax;
  private tk2dSpriteAnimator spriteAnimator;
  private MeshRenderer meshRenderer;
  private float timer;
  private bool animatingDown;
  private bool readyingAnimUp;

  private void Awake()
  {
    this.spriteAnimator = this.GetComponent<tk2dSpriteAnimator>();
    this.meshRenderer = this.GetComponent<MeshRenderer>();
  }

  private void Update()
  {
    if (this.animatingDown && !this.spriteAnimator.Playing)
    {
      this.meshRenderer.enabled = false;
      this.animatingDown = false;
    }
    if ((double) this.timer > 0.0)
      this.timer -= Time.deltaTime;
    if (!this.readyingAnimUp || (double) this.timer > 0.0)
      return;
    this.animatingDown = false;
    this.meshRenderer.enabled = true;
    if (this.randomStartFrameSpriteMax > 0)
      this.spriteAnimator.PlayFromFrame(this.upAnimation, Random.Range(0, this.randomStartFrameSpriteMax));
    else
      this.spriteAnimator.Play(this.upAnimation);
    this.readyingAnimUp = false;
  }

  public void AnimateUp()
  {
    this.readyingAnimUp = true;
    this.timer = this.upDelay;
  }

  public void AnimateDown()
  {
    this.spriteAnimator.Play(this.downAnimation);
    this.animatingDown = true;
  }

  public void ReplayUpAnim()
  {
    this.meshRenderer.enabled = true;
    this.spriteAnimator.PlayFromFrame(0);
  }
}
