// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuScroller
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuScroller : 
  UIBehaviour,
  IMoveHandler,
  IEventSystemHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler,
  IPointerClickHandler,
  ICancelHandler
{
  public ScrollRect scrollRect;
  public Scrollbar scrollbar;
  public HollowKnightInputModule inputModule;
  public float scrollRate = 0.1f;
  public float scrollRepeatRate = 0.02f;
  public float scrollFirstDelay = 0.4f;
  private EventSystem eventSystem;
  private float prevRepeatRate;
  private float prevInitialDelay;

  public void OnSelect(BaseEventData eventData)
  {
    this.prevRepeatRate = this.inputModule.moveRepeatDelayDuration;
    this.prevInitialDelay = this.inputModule.moveRepeatFirstDuration;
    this.inputModule.moveRepeatDelayDuration = this.scrollRepeatRate;
    this.inputModule.moveRepeatFirstDuration = this.scrollFirstDelay;
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.inputModule.moveRepeatDelayDuration = this.prevRepeatRate;
    this.inputModule.moveRepeatFirstDuration = this.prevInitialDelay;
  }

  public void OnSubmit(BaseEventData eventData) => this.OnDeselect(eventData);

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnDeselect((BaseEventData) eventData);
  }

  public void OnCancel(BaseEventData eventData) => this.OnDeselect(eventData);

  public void OnMove(AxisEventData move)
  {
    if (move.moveDir == MoveDirection.Up)
    {
      this.scrollbar.value += this.scrollRate;
    }
    else
    {
      if (move.moveDir != MoveDirection.Down)
        return;
      this.scrollbar.value -= this.scrollRate;
    }
  }
}
