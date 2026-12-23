// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUILayoutAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[HutongGames.PlayMaker.Tooltip("GUILayout base action - don't use!")]
public abstract class GUILayoutAction : FsmStateAction
{
  public LayoutOption[] layoutOptions;
  private GUILayoutOption[] options;

  public GUILayoutOption[] LayoutOptions
  {
    get
    {
      if (this.options == null)
      {
        this.options = new GUILayoutOption[this.layoutOptions.Length];
        for (int index = 0; index < this.layoutOptions.Length; ++index)
          this.options[index] = this.layoutOptions[index].GetGUILayoutOption();
      }
      return this.options;
    }
  }

  public override void Reset() => this.layoutOptions = new LayoutOption[0];
}
