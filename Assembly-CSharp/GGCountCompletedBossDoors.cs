// Decompiled with JetBrains decompiler
// Type: GGCountCompletedBossDoors
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Reflection;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GGCountCompletedBossDoors : FSMUtility.GetIntFsmStateAction
{
  public override int IntValue
  {
    get
    {
      int intValue = 0;
      foreach (FieldInfo field in typeof (PlayerData).GetFields())
      {
        if (field.FieldType == typeof (BossSequenceDoor.Completion) && ((BossSequenceDoor.Completion) field.GetValue((object) GameManager.instance.playerData)).completed)
          ++intValue;
      }
      return intValue;
    }
  }
}
