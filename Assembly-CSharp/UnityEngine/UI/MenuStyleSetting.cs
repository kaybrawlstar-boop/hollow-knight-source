// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuStyleSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuStyleSetting : 
  MenuOptionHorizontal,
  IMoveHandler,
  IEventSystemHandler,
  IPointerClickHandler
{
  private MenuStyles styles;
  private List<int> indexList = new List<int>();

  private void OnEnable()
  {
    this.styles = MenuStyles.Instance;
    if (!(bool) (Object) this.styles || this.styles.styles.Length == 0)
      return;
    List<string> stringList = new List<string>();
    for (int index = 0; index < this.styles.styles.Length; ++index)
    {
      MenuStyles.MenuStyle style = this.styles.styles[index];
      if (style.IsAvailable)
      {
        stringList.Add(style.displayName);
        this.indexList.Add(index);
      }
    }
    this.optionList = stringList.ToArray();
    this.selectedOptionIndex = this.indexList.IndexOf(this.styles.CurrentStyle);
    this.UpdateText();
  }

  public new void OnMove(AxisEventData move)
  {
    if (!this.interactable)
      return;
    if (this.MoveOption(move.moveDir))
      this.UpdateStyle();
    else
      base.OnMove(move);
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    if (!this.interactable)
      return;
    this.PointerClickCheckArrows(eventData);
    this.UpdateStyle();
  }

  private void UpdateStyle()
  {
    if (!(bool) (Object) this.styles)
      return;
    this.styles.SetStyle(this.indexList[this.selectedOptionIndex], true);
  }
}
