// Decompiled with JetBrains decompiler
// Type: BridgeSection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BridgeSection : MonoBehaviour
{
  public tk2dSpriteAnimator sectionAnim;
  public tk2dSpriteAnimator fenceAnim;
  public MeshRenderer fenceRenderer;
  public AudioSource source;
  public AudioSource fenceSource;

  private void Awake() => this.transform.SetPositionZ(0.036f);

  public void Open(BridgeLever lever, bool playAnim = true)
  {
    if (playAnim)
    {
      this.StartCoroutine((IEnumerator) this.Open((float) ((double) Vector2.Distance((Vector2) this.transform.position, (Vector2) lever.transform.position) * 0.10000000149011612 + 0.25)));
    }
    else
    {
      this.sectionAnim.Play("Bridge Activated");
      this.fenceAnim.Play("Fence Activated");
      this.fenceRenderer.enabled = true;
      this.transform.SetPositionZ(1f / 1000f);
    }
  }

  private IEnumerator Open(float waitTime)
  {
    yield return (object) new WaitForSeconds(waitTime);
    this.StartCoroutine((IEnumerator) this.OpenFence());
    this.sectionAnim.Play("Bridge Rise");
    this.source.Play();
    this.transform.SetPositionZ(1f / 1000f);
  }

  private IEnumerator OpenFence()
  {
    yield return (object) new WaitForSeconds(2.5f);
    this.fenceRenderer.enabled = true;
    this.fenceAnim.Play("Fence Rise");
    this.fenceSource.Play();
  }
}
