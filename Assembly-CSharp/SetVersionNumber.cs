// Decompiled with JetBrains decompiler
// Type: SetVersionNumber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Text;
using UnityEngine;

#nullable disable
public class SetVersionNumber : MonoBehaviour
{
  private UnityEngine.UI.Text textUi;

  private void Awake() => this.textUi = this.GetComponent<UnityEngine.UI.Text>();

  private void Start()
  {
    if (!((Object) this.textUi != (Object) null))
      return;
    StringBuilder stringBuilder = new StringBuilder("1.5.78.11833");
    if (CheatManager.IsCheatsEnabled)
      stringBuilder.Append("\n(CHEATS ENABLED)");
    this.textUi.text = stringBuilder.ToString();
  }
}
