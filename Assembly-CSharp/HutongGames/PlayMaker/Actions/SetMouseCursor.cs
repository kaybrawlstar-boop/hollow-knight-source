// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMouseCursor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[Tooltip("Controls the appearance of Mouse Cursor.")]
public class SetMouseCursor : FsmStateAction
{
  public FsmTexture cursorTexture;
  public FsmBool hideCursor;
  public FsmBool lockCursor;

  public override void Reset()
  {
    this.cursorTexture = (FsmTexture) null;
    this.hideCursor = (FsmBool) false;
    this.lockCursor = (FsmBool) false;
  }

  public override void OnEnter()
  {
    PlayMakerGUI.LockCursor = this.lockCursor.Value;
    PlayMakerGUI.HideCursor = this.hideCursor.Value;
    PlayMakerGUI.MouseCursor = this.cursorTexture.Value;
    this.Finish();
  }
}
