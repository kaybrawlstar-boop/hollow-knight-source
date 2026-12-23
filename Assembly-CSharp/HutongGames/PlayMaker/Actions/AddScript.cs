// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AddScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.ScriptControl)]
[HutongGames.PlayMaker.Tooltip("Adds a Script to a Game Object. Use this to change the behaviour of objects on the fly. Optionally remove the Script on exiting the state.")]
public class AddScript : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to add the script to.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Script to add to the GameObject.")]
  [UIHint(UIHint.ScriptComponent)]
  public FsmString script;
  [HutongGames.PlayMaker.Tooltip("Remove the script from the GameObject when this State is exited.")]
  public FsmBool removeOnExit;
  private Component addedComponent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.script = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoAddComponent(this.gameObject.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.gameObject.GameObject.Value);
    this.Finish();
  }

  public override void OnExit()
  {
    if (!this.removeOnExit.Value || !((Object) this.addedComponent != (Object) null))
      return;
    Object.Destroy((Object) this.addedComponent);
  }

  private void DoAddComponent(GameObject go)
  {
    this.addedComponent = go.AddComponent(ReflectionUtils.GetGlobalType(this.script.Value));
    if (!((Object) this.addedComponent == (Object) null))
      return;
    this.LogError("Can't add script: " + this.script.Value);
  }
}
