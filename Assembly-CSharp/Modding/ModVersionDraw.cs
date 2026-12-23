// Decompiled with JetBrains decompiler
// Type: Modding.ModVersionDraw
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
namespace Modding;

/// <inheritdoc />
/// <summary>
///     Class to draw the version information for the mods on the main menu.
/// </summary>
public class ModVersionDraw : MonoBehaviour
{
  private static GUIStyle style = new GUIStyle(GUIStyle.none);
  /// <summary>String to Draw</summary>
  public string drawString;

  /// <summary>Run When GameObject is first active.</summary>
  private void Start()
  {
    ModVersionDraw.style.normal.textColor = Color.white;
    ModVersionDraw.style.alignment = TextAnchor.UpperLeft;
    ModVersionDraw.style.padding = new RectOffset(5, 5, 5, 5);
  }

  /// <summary>Run When Gui is shown.</summary>
  public void OnGUI()
  {
    if ((Object) UIManager.instance == (Object) null)
      return;
    bool flag1 = this.drawString != null;
    if (flag1)
    {
      bool flag2;
      switch (UIManager.instance.uiState)
      {
        case UIState.MAIN_MENU_HOME:
        case UIState.PAUSED:
          flag2 = true;
          break;
        default:
          flag2 = false;
          break;
      }
      flag1 = flag2;
    }
    if (!flag1)
      return;
    GUI.Label(new Rect(0.0f, 0.0f, (float) Screen.width, (float) Screen.height), this.drawString, ModVersionDraw.style);
  }
}
