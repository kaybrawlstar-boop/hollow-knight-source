// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dTextMeshGetPixelPerfect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/TextMesh")]
[Tooltip("Get the pixelPerfect flag of a TextMesh. \nNOTE: The Game Object must have a tk2dTextMesh attached.")]
public class Tk2dTextMeshGetPixelPerfect : FsmStateAction
{
  [RequiredField]
  [Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dTextMesh component attached.")]
  [CheckForComponent(typeof (tk2dTextMesh))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [Tooltip("(Deprecated in 2D Toolkit 2.0) Is the text pixelPerfect")]
  [UIHint(UIHint.Variable)]
  public FsmBool pixelPerfect;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.pixelPerfect = (FsmBool) null;
  }

  public override void OnEnter() => this.Finish();
}
