// Decompiled with JetBrains decompiler
// Type: ShadowGateColliderControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ShadowGateColliderControl : MonoBehaviour
{
  public Collider2D disableCollider;
  private bool unlocked;
  private EventRegister eventRegister;

  private void Awake() => this.eventRegister = this.GetComponent<EventRegister>();

  private void Start()
  {
    if ((bool) (Object) this.eventRegister)
      this.eventRegister.OnReceivedEvent += new EventRegister.RegisteredEvent(this.Setup);
    this.Setup();
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.eventRegister)
      return;
    this.eventRegister.OnReceivedEvent -= new EventRegister.RegisteredEvent(this.Setup);
  }

  private void Setup()
  {
    if (!GameManager.instance.playerData.GetBool("hasShadowDash"))
      return;
    this.unlocked = true;
  }

  private void FixedUpdate()
  {
    if (!this.unlocked)
      return;
    if (HeroController.instance.cState.dashing && this.disableCollider.enabled)
      this.disableCollider.enabled = false;
    if (HeroController.instance.cState.dashing || this.disableCollider.enabled)
      return;
    this.disableCollider.enabled = true;
  }
}
