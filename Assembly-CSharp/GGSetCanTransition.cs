// Decompiled with JetBrains decompiler
// Type: GGSetCanTransition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight/GG")]
public class GGSetCanTransition : FSMUtility.SetBoolFsmStateAction
{
  public override bool BoolValue
  {
    set
    {
      if (!(bool) (Object) BossSceneController.Instance)
        return;
      BossSceneController.Instance.CanTransition = value;
    }
  }
}
