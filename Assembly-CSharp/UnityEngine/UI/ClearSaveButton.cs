// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ClearSaveButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class ClearSaveButton : 
  MenuButton,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerClickHandler,
  ISelectHandler
{
  public SaveSlotButton saveSlotButton;

  public new void OnSubmit(BaseEventData eventData)
  {
    this.ForceDeselect();
    this.saveSlotButton.ClearSavePrompt();
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public new void OnSelect(BaseEventData eventData)
  {
    base.OnSelect(eventData);
    if (this.GetComponent<CanvasGroup>().interactable)
      return;
    this.StartCoroutine((IEnumerator) this.SelectAfterFrame(this.navigation.selectOnLeft.gameObject));
  }

  private IEnumerator SelectAfterFrame(GameObject gameObject)
  {
    yield return (object) new WaitForEndOfFrame();
    EventSystem.current.SetSelectedGameObject(gameObject);
  }
}
