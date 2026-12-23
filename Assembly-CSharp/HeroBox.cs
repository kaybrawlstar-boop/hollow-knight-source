// Decompiled with JetBrains decompiler
// Type: HeroBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class HeroBox : MonoBehaviour
{
  public static bool inactive;
  private HeroController heroCtrl;
  private GameObject damagingObject;
  private bool isHitBuffered;
  private int damageDealt;
  private int hazardType;
  private CollisionSide collisionSide;

  private void Start() => this.heroCtrl = HeroController.instance;

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (HeroBox.inactive)
      return;
    this.CheckForDamage(otherCollider);
  }

  private void OnTriggerStay2D(Collider2D otherCollider)
  {
    if (HeroBox.inactive)
      return;
    this.CheckForDamage(otherCollider);
  }

  private void CheckForDamage(Collider2D otherCollider)
  {
    if (FSMUtility.ContainsFSM(otherCollider.gameObject, "damages_hero"))
    {
      PlayMakerFSM fsm = FSMUtility.LocateFSM(otherCollider.gameObject, "damages_hero");
      int damageAmount = FSMUtility.GetInt(fsm, "damageDealt");
      int hazardType = FSMUtility.GetInt(fsm, "hazardType");
      if ((double) otherCollider.transform.position.x > (double) this.transform.position.x)
        this.heroCtrl.TakeDamage(otherCollider.gameObject, CollisionSide.right, damageAmount, hazardType);
      else
        this.heroCtrl.TakeDamage(otherCollider.gameObject, CollisionSide.left, damageAmount, hazardType);
    }
    else
    {
      DamageHero component = otherCollider.gameObject.GetComponent<DamageHero>();
      if (!((Object) component != (Object) null) || this.heroCtrl.cState.shadowDashing && component.shadowDashHazard)
        return;
      this.damageDealt = component.damageDealt;
      this.hazardType = component.hazardType;
      this.damagingObject = otherCollider.gameObject;
      this.collisionSide = (double) this.damagingObject.transform.position.x > (double) this.transform.position.x ? CollisionSide.right : CollisionSide.left;
      if (!HeroBox.IsHitTypeBuffered(this.hazardType))
        this.ApplyBufferedHit();
      else
        this.isHitBuffered = true;
    }
  }

  private static bool IsHitTypeBuffered(int hazardType) => hazardType == 0;

  private void LateUpdate()
  {
    if (!this.isHitBuffered)
      return;
    this.ApplyBufferedHit();
  }

  private void ApplyBufferedHit()
  {
    this.heroCtrl.TakeDamage(this.damagingObject, this.collisionSide, this.damageDealt, this.hazardType);
    this.isHitBuffered = false;
  }
}
