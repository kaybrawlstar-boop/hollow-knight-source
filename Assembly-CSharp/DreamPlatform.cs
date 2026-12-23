// Decompiled with JetBrains decompiler
// Type: DreamPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class DreamPlatform : MonoBehaviour
{
  public TriggerEnterEvent outerCollider;
  public TriggerEnterEvent innerCollider;
  public Animator animator;
  public AudioClip activateSound;
  public AudioClip deactivateSound;
  private bool visible;
  public bool showOnEnable;
  private AudioSource audioSource;

  private void Awake() => this.audioSource = this.GetComponent<AudioSource>();

  private void Start()
  {
    if (this.showOnEnable)
      return;
    if ((bool) (Object) this.outerCollider)
      this.outerCollider.OnTriggerExited += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.Hide());
    if (!(bool) (Object) this.innerCollider)
      return;
    this.innerCollider.OnTriggerEntered += (TriggerEnterEvent.CollisionEvent) ((collider, sender) => this.Show());
  }

  private void OnEnable()
  {
    if (!this.showOnEnable)
      return;
    this.Show();
  }

  public void Show()
  {
    if (this.visible)
      return;
    this.PlayAnimation(nameof (Show));
    this.activateSound.PlayOnSource(this.audioSource, 0.85f, 1.15f);
    this.visible = true;
  }

  public void Hide()
  {
    if (!this.visible)
      return;
    this.PlayAnimation(nameof (Hide));
    this.deactivateSound.PlayOnSource(this.audioSource, 0.85f, 1.15f);
    this.visible = false;
  }

  private void PlayAnimation(string animationName)
  {
    if (!(bool) (Object) this.animator)
      return;
    this.animator.Play(animationName);
  }
}
