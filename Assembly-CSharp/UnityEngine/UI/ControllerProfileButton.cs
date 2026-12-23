// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ControllerProfileButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class ControllerProfileButton : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  ISubmitHandler,
  IPointerClickHandler
{
  public Animator leftCursor;
  public Animator rightCursor;
  public Image highlightCursor;
  public MenuAudioController uiAudioPlayer;
  private GameObject prevSelectedObject;
  private bool dontPlaySelectSound;

  public void OnSelect(BaseEventData eventData)
  {
    this.leftCursor.ResetTrigger("hide");
    this.rightCursor.ResetTrigger("hide");
    this.leftCursor.SetTrigger("show");
    this.rightCursor.SetTrigger("show");
    if (!this.dontPlaySelectSound)
      this.uiAudioPlayer.PlaySelect();
    else
      this.dontPlaySelectSound = false;
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.StartCoroutine((IEnumerator) this.ValidateDeselect());
  }

  public void OnSubmit(BaseEventData eventData) => this.highlightCursor.gameObject.SetActive(true);

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  private IEnumerator ValidateDeselect()
  {
    this.prevSelectedObject = EventSystem.current.currentSelectedGameObject;
    yield return (object) new WaitForEndOfFrame();
    if ((Object) EventSystem.current.currentSelectedGameObject != (Object) null)
    {
      this.leftCursor.ResetTrigger("show");
      this.rightCursor.ResetTrigger("show");
      this.leftCursor.SetTrigger("hide");
      this.rightCursor.SetTrigger("hide");
    }
    else
    {
      this.dontPlaySelectSound = true;
      EventSystem.current.SetSelectedGameObject(this.prevSelectedObject);
    }
  }
}
