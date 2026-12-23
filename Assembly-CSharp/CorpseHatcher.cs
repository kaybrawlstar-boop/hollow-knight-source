// Decompiled with JetBrains decompiler
// Type: CorpseHatcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CorpseHatcher : Corpse
{
  protected override void Smash()
  {
    if (!this.hitAcid)
    {
      GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 40, (short) 40, 15f, 20f, 75f, 105f);
      GameObject withTag = GameObject.FindWithTag("Extra Tag");
      if ((bool) (Object) withTag)
      {
        for (int index1 = 0; index1 < 2; ++index1)
        {
          int index2 = Random.Range(0, withTag.transform.childCount);
          Transform child = withTag.transform.GetChild(index2);
          if ((bool) (Object) child)
          {
            child.SetParent((Transform) null);
            child.position = this.transform.position;
            FSMUtility.SendEventToGameObject(child.gameObject, "SPAWN");
          }
        }
      }
    }
    base.Smash();
  }
}
