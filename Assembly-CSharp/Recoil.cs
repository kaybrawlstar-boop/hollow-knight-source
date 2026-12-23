// Decompiled with JetBrains decompiler
// Type: Recoil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class Recoil : MonoBehaviour
{
  private Rigidbody2D body;
  private Collider2D bodyCollider;
  [SerializeField]
  public bool freezeInPlace;
  [SerializeField]
  private bool stopVelocityXWhenRecoilingUp;
  [SerializeField]
  private bool preventRecoilUp;
  [SerializeField]
  private float recoilSpeedBase;
  [SerializeField]
  private float recoilDuration;
  private bool skipFreezingByController;
  private Recoil.States state;
  private float recoilTimeRemaining;
  private float recoilSpeed;
  private Sweep recoilSweep;
  private bool isRecoilSweeping;
  private const int SweepLayerMask = 256 /*0x0100*/;

  public bool SkipFreezingByController
  {
    get => this.skipFreezingByController;
    set => this.skipFreezingByController = value;
  }

  public event Recoil.FreezeEvent OnHandleFreeze;

  public event Recoil.CancelRecoilEvent OnCancelRecoil;

  public bool IsRecoiling
  {
    get => this.state == Recoil.States.Recoiling || this.state == Recoil.States.Frozen;
  }

  protected void Reset()
  {
    this.freezeInPlace = false;
    this.stopVelocityXWhenRecoilingUp = true;
    this.recoilDuration = 0.5f;
    this.recoilSpeedBase = 15f;
    this.preventRecoilUp = false;
  }

  protected void Awake()
  {
    this.body = this.GetComponent<Rigidbody2D>();
    this.bodyCollider = this.GetComponent<Collider2D>();
  }

  private void OnEnable() => this.CancelRecoil();

  public void RecoilByHealthManagerFSMParameters()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "health_manager_enemy");
    int cardinalDirection = DirectionUtils.GetCardinalDirection(fsmOnGameObject.FsmVariables.GetFsmFloat("Attack Direction").Value);
    int num = fsmOnGameObject.FsmVariables.GetFsmInt("Attack Type").Value;
    float attackMagnitude = fsmOnGameObject.FsmVariables.GetFsmFloat("Attack Magnitude").Value;
    this.RecoilByDirection(cardinalDirection, attackMagnitude);
  }

  public void RecoilByDamage(HitInstance damageInstance)
  {
    this.RecoilByDirection(DirectionUtils.GetCardinalDirection(damageInstance.Direction), damageInstance.MagnitudeMultiplier);
  }

  public void RecoilByDirection(int attackDirection, float attackMagnitude)
  {
    if (this.state != Recoil.States.Ready)
      return;
    if (this.freezeInPlace)
    {
      this.Freeze();
    }
    else
    {
      if (attackDirection == 1 && this.preventRecoilUp)
        return;
      if ((Object) this.bodyCollider == (Object) null)
        this.bodyCollider = this.GetComponent<Collider2D>();
      this.state = Recoil.States.Recoiling;
      this.recoilSpeed = this.recoilSpeedBase * attackMagnitude;
      this.recoilSweep = new Sweep(this.bodyCollider, attackDirection, 3);
      this.isRecoilSweeping = true;
      this.recoilTimeRemaining = this.recoilDuration;
      switch (attackDirection)
      {
        case 0:
          FSMUtility.SendEventToGameObject(this.gameObject, "RECOIL HORIZONTAL");
          FSMUtility.SendEventToGameObject(this.gameObject, "HIT RIGHT");
          break;
        case 1:
          FSMUtility.SendEventToGameObject(this.gameObject, "HIT UP");
          break;
        case 2:
          FSMUtility.SendEventToGameObject(this.gameObject, "RECOIL HORIZONTAL");
          FSMUtility.SendEventToGameObject(this.gameObject, "HIT LEFT");
          break;
        case 3:
          FSMUtility.SendEventToGameObject(this.gameObject, "HIT DOWN");
          break;
      }
      this.UpdatePhysics(0.0f);
    }
  }

  public void CancelRecoil()
  {
    if (this.state == Recoil.States.Ready)
      return;
    this.state = Recoil.States.Ready;
    if (this.OnCancelRecoil == null)
      return;
    this.OnCancelRecoil();
  }

  private void Freeze()
  {
    if (this.skipFreezingByController)
    {
      if (this.OnHandleFreeze != null)
        this.OnHandleFreeze();
      this.state = Recoil.States.Ready;
    }
    else
    {
      this.state = Recoil.States.Frozen;
      if ((Object) this.body != (Object) null)
        this.body.velocity = Vector2.zero;
      PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "Climber Control");
      if ((Object) fsmOnGameObject != (Object) null)
        fsmOnGameObject.SendEvent("FREEZE IN PLACE");
      this.recoilTimeRemaining = this.recoilDuration;
      this.UpdatePhysics(0.0f);
    }
  }

  protected void FixedUpdate() => this.UpdatePhysics(Time.fixedDeltaTime);

  private void UpdatePhysics(float deltaTime)
  {
    if (this.state == Recoil.States.Frozen)
    {
      if ((Object) this.body != (Object) null)
        this.body.velocity = Vector2.zero;
      this.recoilTimeRemaining -= deltaTime;
      if ((double) this.recoilTimeRemaining > 0.0)
        return;
      this.CancelRecoil();
    }
    else
    {
      if (this.state != Recoil.States.Recoiling)
        return;
      if (this.isRecoilSweeping)
      {
        float clippedDistance;
        if (this.recoilSweep.Check((Vector2) this.transform.position, this.recoilSpeed * deltaTime, 256 /*0x0100*/, out clippedDistance))
          this.isRecoilSweeping = false;
        if ((double) clippedDistance > (double) Mathf.Epsilon)
          this.transform.Translate((Vector3) (this.recoilSweep.Direction * clippedDistance), Space.World);
      }
      this.recoilTimeRemaining -= deltaTime;
      if ((double) this.recoilTimeRemaining > 0.0)
        return;
      this.CancelRecoil();
    }
  }

  public void SetRecoilSpeed(float newSpeed) => this.recoilSpeedBase = newSpeed;

  public delegate void FreezeEvent();

  public delegate void CancelRecoilEvent();

  private enum States
  {
    Ready,
    Frozen,
    Recoiling,
  }
}
