// Decompiled with JetBrains decompiler
// Type: OpeningGameplayCredits
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class OpeningGameplayCredits : MonoBehaviour
{
  public Animator animator;
  private PlayerData pd;

  private void Start()
  {
    this.pd = PlayerData.instance;
    if (this.pd.GetBool("openingCreditsPlayed"))
      return;
    if ((bool) (Object) this.animator)
      this.animator.SetBool("playCredits", true);
    this.pd.SetBoolSwappedArgs(true, "openingCreditsPlayed");
  }
}
