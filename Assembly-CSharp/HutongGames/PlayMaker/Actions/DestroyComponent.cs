// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Destroys a Component of an Object.")]
public class DestroyComponent : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject that owns the Component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.ScriptComponent)]
  [HutongGames.PlayMaker.Tooltip("The name of the Component to destroy.")]
  public FsmString component;
  private Component aComponent;

  public override void Reset()
  {
    this.aComponent = (Component) null;
    this.gameObject = (FsmOwnerDefault) null;
    this.component = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.DoDestroyComponent(this.gameObject.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.gameObject.GameObject.Value);
    this.Finish();
  }

  private void DoDestroyComponent(GameObject go)
  {
    this.aComponent = go.GetComponent(ReflectionUtils.GetGlobalType(this.component.Value));
    if ((Object) this.aComponent == (Object) null)
      this.LogError("No such component: " + this.component.Value);
    else
      Object.Destroy((Object) this.aComponent);
  }
}
