// Decompiled with JetBrains decompiler
// Type: InfectedBurstLarge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InfectedBurstLarge : MonoBehaviour
{
  public AudioSource audioSource;
  public GameObject effects;
  public SpriteRenderer spriteRenderer;
  public Animator animator;
  public CircleCollider2D circleCollider;
  private VibrationPlayer vibration;

  private void Awake() => this.vibration = this.GetComponent<VibrationPlayer>();

  private void Start() => this.audioSource.pitch = Random.Range(0.8f, 1.2f);

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (!(otherCollider.gameObject.tag == "Nail Attack") && !(otherCollider.gameObject.tag == "Hero Spell") && (!(otherCollider.tag == "HeroBox") || !HeroController.instance.cState.superDashing))
      return;
    this.audioSource.Play();
    this.effects.SetActive(true);
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 15, (short) 15, 10f, 20f, 40f, 140f);
    this.spriteRenderer.enabled = false;
    this.animator.enabled = false;
    this.circleCollider.enabled = false;
    if (!(bool) (Object) this.vibration)
      return;
    this.vibration.Play();
  }
}
