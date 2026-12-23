// Decompiled with JetBrains decompiler
// Type: HidePromptMarker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class HidePromptMarker : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmGameObject storedObject;

  public override void Reset() => this.storedObject = new FsmGameObject();

  public override void OnEnter()
  {
    if ((bool) (Object) this.storedObject.Value)
    {
      PromptMarker component = this.storedObject.Value.GetComponent<PromptMarker>();
      if ((bool) (Object) component)
      {
        component.Hide();
        this.storedObject.Value = (GameObject) null;
      }
    }
    this.Finish();
  }
}
