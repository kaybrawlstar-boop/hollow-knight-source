// Decompiled with JetBrains decompiler
// Type: BossSequenceBindingsDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Reflection;
using UnityEngine;

#nullable disable
public class BossSequenceBindingsDisplay : MonoBehaviour
{
  public GameObject[] bindingIcons;

  private void Start()
  {
    int num = BossSequenceBindingsDisplay.CountCompletedBindings();
    for (int index = 0; index < this.bindingIcons.Length; ++index)
      this.bindingIcons[index].SetActive(index < num);
  }

  public static void CountBindings(out int total, out int completed)
  {
    total = 0;
    completed = 0;
    foreach (FieldInfo field in typeof (PlayerData).GetFields())
    {
      if (field.FieldType == typeof (BossSequenceDoor.Completion))
      {
        BossSequenceDoor.Completion completion = (BossSequenceDoor.Completion) field.GetValue((object) GameManager.instance.playerData);
        if (completion.completed)
        {
          if (completion.boundNail)
            ++completed;
          if (completion.boundShell)
            ++completed;
          if (completion.boundCharms)
            ++completed;
          if (completion.boundSoul)
            ++completed;
        }
        total += 4;
      }
    }
  }

  public static int CountCompletedBindings()
  {
    int total = 0;
    int completed = 0;
    BossSequenceBindingsDisplay.CountBindings(out total, out completed);
    return completed;
  }

  public static int CountTotalBindings()
  {
    int total = 0;
    int completed = 0;
    BossSequenceBindingsDisplay.CountBindings(out total, out completed);
    return total;
  }
}
