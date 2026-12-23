// Decompiled with JetBrains decompiler
// Type: HeroActions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;

#nullable disable
public class HeroActions : PlayerActionSet
{
  public PlayerAction left;
  public PlayerAction right;
  public PlayerAction up;
  public PlayerAction down;
  public PlayerAction menuSubmit;
  public PlayerAction menuCancel;
  public PlayerTwoAxisAction moveVector;
  public PlayerAction rs_up;
  public PlayerAction rs_down;
  public PlayerAction rs_left;
  public PlayerAction rs_right;
  public PlayerTwoAxisAction rightStick;
  public PlayerAction jump;
  public PlayerAction evade;
  public PlayerAction dash;
  public PlayerAction superDash;
  public PlayerAction dreamNail;
  public PlayerAction attack;
  public PlayerAction cast;
  public PlayerAction focus;
  public PlayerAction quickMap;
  public PlayerAction quickCast;
  public PlayerAction textSpeedup;
  public PlayerAction skipCutscene;
  public PlayerAction openInventory;
  public PlayerAction paneRight;
  public PlayerAction paneLeft;
  public PlayerAction pause;

  public HeroActions()
  {
    this.menuSubmit = this.CreatePlayerAction("Submit");
    this.menuCancel = this.CreatePlayerAction("Cancel");
    this.left = this.CreatePlayerAction("Left");
    this.left.StateThreshold = 0.3f;
    this.right = this.CreatePlayerAction("Right");
    this.right.StateThreshold = 0.3f;
    this.up = this.CreatePlayerAction("Up");
    this.up.StateThreshold = 0.5f;
    this.down = this.CreatePlayerAction("Down");
    this.down.StateThreshold = 0.5f;
    this.moveVector = this.CreateTwoAxisPlayerAction(this.left, this.right, this.down, this.up);
    this.moveVector.LowerDeadZone = 0.15f;
    this.moveVector.UpperDeadZone = 0.95f;
    this.rs_up = this.CreatePlayerAction("RS_Up");
    this.rs_up.StateThreshold = 0.5f;
    this.rs_down = this.CreatePlayerAction("RS_Down");
    this.rs_down.StateThreshold = 0.5f;
    this.rs_left = this.CreatePlayerAction("RS_Left");
    this.rs_left.StateThreshold = 0.3f;
    this.rs_right = this.CreatePlayerAction("RS_Right");
    this.rs_right.StateThreshold = 0.3f;
    this.rightStick = this.CreateTwoAxisPlayerAction(this.rs_left, this.rs_right, this.rs_down, this.rs_up);
    this.rightStick.LowerDeadZone = 0.15f;
    this.rightStick.UpperDeadZone = 0.95f;
    this.jump = this.CreatePlayerAction("Jump");
    this.attack = this.CreatePlayerAction("Attack");
    this.evade = this.CreatePlayerAction("Evade");
    this.dash = this.CreatePlayerAction("Dash");
    this.superDash = this.CreatePlayerAction("Super Dash");
    this.dreamNail = this.CreatePlayerAction("Dream Nail");
    this.cast = this.CreatePlayerAction("Cast");
    this.focus = this.CreatePlayerAction("Focus");
    this.quickMap = this.CreatePlayerAction("Quick Map");
    this.quickCast = this.CreatePlayerAction("Quick Cast");
    this.textSpeedup = this.CreatePlayerAction("TextSpeedup");
    this.skipCutscene = this.CreatePlayerAction("SkipCutscene");
    this.openInventory = this.CreatePlayerAction(nameof (openInventory));
    this.paneRight = this.CreatePlayerAction("Pane Right");
    this.paneLeft = this.CreatePlayerAction("Pane Left");
    this.pause = this.CreatePlayerAction("Pause");
  }
}
