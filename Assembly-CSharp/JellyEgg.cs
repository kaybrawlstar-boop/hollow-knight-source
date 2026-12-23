// Decompiled with JetBrains decompiler
// Type: JellyEgg
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class JellyEgg : MonoBehaviour
{
  public bool bomb;
  public GameObject explosionObject;
  public ParticleSystem popEffect;
  public GameObject strikeEffect;
  public MeshRenderer meshRenderer;
  public AudioSource audioSource;
  public VibrationData popVibration;
  public CircleCollider2D circleCollider;
  public GameObject falseShiny;
  public GameObject shinyItem;

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (!(otherCollider.gameObject.tag == "Nail Attack") && !(otherCollider.gameObject.tag == "Hero Spell") && !(otherCollider.gameObject.tag == "HeroBox"))
      return;
    this.Burst();
  }

  private void Burst()
  {
    this.meshRenderer.enabled = false;
    this.popEffect.Play();
    this.audioSource.Play();
    this.circleCollider.enabled = false;
    if (this.bomb)
    {
      this.explosionObject.Spawn(this.transform.position, this.transform.localRotation);
    }
    else
    {
      float num = Random.Range(1f, 1.5f);
      this.strikeEffect.transform.localScale = new Vector3(num, num, num);
      this.strikeEffect.transform.localEulerAngles = new Vector3(this.strikeEffect.transform.localEulerAngles.x, this.strikeEffect.transform.localEulerAngles.y, Random.Range(0.0f, 360f));
      this.strikeEffect.SetActive(true);
      if ((Object) this.falseShiny != (Object) null)
        this.falseShiny.SetActive(false);
      if ((Object) this.shinyItem != (Object) null)
        this.shinyItem.SetActive(true);
      VibrationManager.PlayVibrationClipOneShot(this.popVibration);
    }
  }
}
