// Decompiled with JetBrains decompiler
// Type: DamageEnemies
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class DamageEnemies : MonoBehaviour
{
  public AttackTypes attackType = AttackTypes.Generic;
  public bool circleDirection;
  public int damageDealt;
  public float direction;
  public bool ignoreInvuln = true;
  public float magnitudeMult;
  public bool moveDirection;
  public SpecialTypes specialType;
  private List<Collider2D> enteredColliders = new List<Collider2D>();

  private void Reset()
  {
    foreach (PlayMakerFSM component in this.GetComponents<PlayMakerFSM>())
    {
      if (component.FsmName == "damages_enemy")
      {
        this.attackType = (AttackTypes) component.FsmVariables.GetFsmInt("attackType").Value;
        this.circleDirection = component.FsmVariables.GetFsmBool("circleDirection").Value;
        this.damageDealt = component.FsmVariables.GetFsmInt("damageDealt").Value;
        this.direction = component.FsmVariables.GetFsmFloat("direction").Value;
        this.ignoreInvuln = component.FsmVariables.GetFsmBool("Ignore Invuln").Value;
        this.magnitudeMult = component.FsmVariables.GetFsmFloat("magnitudeMult").Value;
        this.moveDirection = component.FsmVariables.GetFsmBool("moveDirection").Value;
        this.specialType = (SpecialTypes) component.FsmVariables.GetFsmInt("Special Type").Value;
        break;
      }
    }
  }

  private void OnCollisionEnter2D(Collision2D collision) => this.DoDamage(collision.gameObject);

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.enabled)
      return;
    switch (collision.gameObject.layer)
    {
      case 9:
        break;
      case 20:
        break;
      case 26:
        break;
      case 31 /*0x1F*/:
        break;
      default:
        if (collision.CompareTag("Geo") || this.enteredColliders.Contains(collision))
          break;
        this.enteredColliders.Add(collision);
        break;
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (!this.enteredColliders.Contains(collision))
      return;
    this.enteredColliders.Remove(collision);
  }

  private void OnDisable() => this.enteredColliders.Clear();

  private void FixedUpdate()
  {
    for (int index = this.enteredColliders.Count - 1; index >= 0; --index)
    {
      Collider2D enteredCollider = this.enteredColliders[index];
      if ((Object) enteredCollider == (Object) null || !enteredCollider.isActiveAndEnabled)
        this.enteredColliders.RemoveAt(index);
      else
        this.DoDamage(enteredCollider.gameObject);
    }
  }

  private void DoDamage(GameObject target)
  {
    if (this.damageDealt <= 0)
      return;
    FSMUtility.SendEventToGameObject(target, "TAKE DAMAGE");
    HitTaker.Hit(target, new HitInstance()
    {
      Source = this.gameObject,
      AttackType = this.attackType,
      CircleDirection = this.circleDirection,
      DamageDealt = this.damageDealt,
      Direction = this.direction,
      IgnoreInvulnerable = this.ignoreInvuln,
      MagnitudeMultiplier = this.magnitudeMult,
      MoveAngle = 0.0f,
      MoveDirection = this.moveDirection,
      Multiplier = 1f,
      SpecialType = this.specialType,
      IsExtraDamage = false
    });
  }
}
