// Decompiled with JetBrains decompiler
// Type: FadeColorFader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class FadeColorFader : FsmStateAction
{
  public FsmOwnerDefault target;
  [ObjectType(typeof (FadeColorFader.FadeType))]
  public FsmEnum fadeType;
  public FsmBool useChildren;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.fadeType = (FsmEnum) null;
    this.useChildren = new FsmBool((FsmBool) true);
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      ColorFader[] colorFaderArray;
      if (this.useChildren.Value)
        colorFaderArray = safe.GetComponentsInChildren<ColorFader>();
      else
        colorFaderArray = new ColorFader[1]
        {
          safe.GetComponent<ColorFader>()
        };
      foreach (ColorFader colorFader in colorFaderArray)
        colorFader.Fade((FadeColorFader.FadeType) this.fadeType.Value == FadeColorFader.FadeType.UP);
    }
    this.Finish();
  }

  public enum FadeType
  {
    UP,
    DOWN,
  }
}
