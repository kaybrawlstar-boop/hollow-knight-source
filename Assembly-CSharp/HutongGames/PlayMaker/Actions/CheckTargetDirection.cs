// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CheckTargetDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[Tooltip("Check whether target is left/right/up/down relative to object")]
public class CheckTargetDirection : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmGameObject target;
  public FsmEvent aboveEvent;
  public FsmEvent belowEvent;
  public FsmEvent rightEvent;
  public FsmEvent leftEvent;
  [UIHint(UIHint.Variable)]
  public FsmBool aboveBool;
  [UIHint(UIHint.Variable)]
  public FsmBool belowBool;
  [UIHint(UIHint.Variable)]
  public FsmBool rightBool;
  [UIHint(UIHint.Variable)]
  public FsmBool leftBool;
  private FsmGameObject self;
  private FsmFloat x;
  private FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this.DoCheckDirection();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    this.DoCheckDirection();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoCheckDirection()
  {
    double x1 = (double) this.self.Value.transform.position.x;
    float y1 = this.self.Value.transform.position.y;
    float x2 = this.target.Value.transform.position.x;
    float y2 = this.target.Value.transform.position.y;
    if (x1 < (double) x2)
    {
      this.Fsm.Event(this.rightEvent);
      this.rightBool.Value = true;
    }
    else
      this.rightBool.Value = false;
    if (x1 > (double) x2)
    {
      this.Fsm.Event(this.leftEvent);
      this.leftBool.Value = true;
    }
    else
      this.leftBool.Value = false;
    if ((double) y1 < (double) y2)
    {
      this.Fsm.Event(this.aboveEvent);
      this.aboveBool.Value = true;
    }
    else
      this.aboveBool.Value = false;
    if ((double) y1 > (double) y2)
    {
      this.Fsm.Event(this.belowEvent);
      this.belowBool.Value = true;
    }
    else
      this.belowBool.Value = false;
  }
}
