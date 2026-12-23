// Decompiled with JetBrains decompiler
// Type: HitInstance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public struct HitInstance
{
  public GameObject Source;
  public AttackTypes AttackType;
  public bool CircleDirection;
  public int DamageDealt;
  public float Direction;
  public bool IgnoreInvulnerable;
  public float MagnitudeMultiplier;
  public float MoveAngle;
  public bool MoveDirection;
  public float Multiplier;
  public SpecialTypes SpecialType;
  public bool IsExtraDamage;

  public float GetActualDirection(Transform target)
  {
    if (!((UnityEngine.Object) this.Source != (UnityEngine.Object) null) || !((UnityEngine.Object) target != (UnityEngine.Object) null) || !this.CircleDirection)
      return this.Direction;
    Vector2 vector2 = (Vector2) target.position - (Vector2) this.Source.transform.position;
    return Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
  }
}
