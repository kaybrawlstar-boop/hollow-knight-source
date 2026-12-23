// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GameObjectExists
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Checks to see if a Game Object exists in the scene by Name and/or Tag.")]
public class GameObjectExists : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("The name of the GameObject to find. You can leave this empty if you specify a Tag.")]
  public FsmString objectName;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Find a GameObject with this tag. If Object Name is specified then both name and Tag must match.")]
  public FsmString withTag;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a boolean variable.")]
  public FsmBool result;

  public override void Reset()
  {
    this.objectName = (FsmString) "";
    this.withTag = (FsmString) "Untagged";
    this.result = (FsmBool) null;
  }

  public override void OnEnter()
  {
    this.Finish();
    if (this.withTag.Value != "Untagged")
    {
      if (!string.IsNullOrEmpty(this.objectName.Value))
      {
        foreach (Object @object in GameObject.FindGameObjectsWithTag(this.withTag.Value))
        {
          if (@object.name == this.objectName.Value)
          {
            this.result.Value = true;
            return;
          }
        }
        this.result.Value = false;
      }
      else if ((Object) GameObject.FindGameObjectWithTag(this.withTag.Value) != (Object) null)
        this.result.Value = true;
      else
        this.result.Value = false;
    }
    else
    {
      if (!((Object) GameObject.Find(this.objectName.Value) == (Object) null))
        return;
      this.result.Value = true;
    }
  }

  public override string ErrorCheck()
  {
    return string.IsNullOrEmpty(this.objectName.Value) && string.IsNullOrEmpty(this.withTag.Value) ? "Please specify Name, Tag, or both for the object you are looking for." : (string) null;
  }
}
