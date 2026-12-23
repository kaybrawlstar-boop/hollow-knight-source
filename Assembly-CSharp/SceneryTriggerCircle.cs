// Decompiled with JetBrains decompiler
// Type: SceneryTriggerCircle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SceneryTriggerCircle : MonoBehaviour
{
  private Animator animator;
  private CircleCollider2D[] col2ds;
  private int enterCount;
  public AudioSource audioSource;
  public AudioClip activateSound;
  public AudioClip deactivateSound;

  public bool active { get; private set; }

  private void Awake()
  {
    this.col2ds = this.GetComponentsInChildren<CircleCollider2D>();
    this.animator = this.GetComponentInChildren<Animator>();
    if (this.col2ds.Length <= 2 && this.col2ds.Length >= 2)
      return;
    Debug.LogError((object) "Scenery Trigger requires exactly two Collider components attached to work correctly.");
    this.gameObject.SetActive(false);
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.gameObject.layer != 9)
      return;
    if (this.enterCount == 0)
    {
      this.enterCount = 1;
    }
    else
    {
      if (this.enterCount != 1)
        return;
      this.active = true;
      this.animator.Play("Show");
      if ((Object) this.activateSound != (Object) null && (Object) this.audioSource != (Object) null)
      {
        this.RandomizePitch(this.audioSource, 0.85f, 1.15f);
        this.audioSource.PlayOneShot(this.activateSound);
      }
      this.enterCount = 2;
    }
  }

  private void OnTriggerStay2D(Collider2D other)
  {
    if (other.gameObject.layer != 9 || this.enterCount != 0)
      return;
    this.enterCount = 1;
  }

  private void OnTriggerExit2D(Collider2D other)
  {
    if (other.gameObject.layer != 9)
      return;
    if (this.enterCount == 1)
    {
      this.active = false;
      this.animator.Play("Hide");
      if ((Object) this.deactivateSound != (Object) null && (Object) this.audioSource != (Object) null)
      {
        this.RandomizePitch(this.audioSource, 0.85f, 1.15f);
        this.audioSource.PlayOneShot(this.deactivateSound);
      }
      this.enterCount = 0;
    }
    else
    {
      if (this.enterCount != 2)
        return;
      this.enterCount = 1;
    }
  }

  private void RandomizePitch(AudioSource src, float minPitch, float maxPitch)
  {
    float num = Random.Range(minPitch, maxPitch);
    src.pitch = num;
  }

  private void ResetPitch(AudioSource src) => src.pitch = 1f;
}
