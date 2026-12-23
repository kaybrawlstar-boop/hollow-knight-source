// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuOptionHorizontal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuOptionHorizontal : 
  MenuSelectable,
  IMoveHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerClickHandler
{
  [Header("Option List Settings")]
  public Text optionText;
  public string[] optionList;
  public int selectedOptionIndex;
  public MenuSetting menuSetting;
  [Header("Interaction")]
  public MenuOptionHorizontal.ApplyOnType applySettingOn;
  [Header("Localization")]
  public bool localizeText;
  public string sheetTitle;
  protected GameManager gm;

  private void Awake() => this.gm = GameManager.instance;

  private new void OnEnable()
  {
    this.gm.RefreshLanguageText += new GameManager.RefreshLanguage(this.UpdateText);
    this.UpdateText();
  }

  private new void OnDisable()
  {
    this.gm.RefreshLanguageText -= new GameManager.RefreshLanguage(this.UpdateText);
  }

  public new void OnMove(AxisEventData move)
  {
    if (!this.interactable || this.MoveOption(move.moveDir))
      return;
    base.OnMove(move);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.interactable)
      return;
    this.PointerClickCheckArrows(eventData);
  }

  protected bool MoveOption(MoveDirection dir)
  {
    switch (dir)
    {
      case MoveDirection.Left:
        this.DecrementOption();
        break;
      case MoveDirection.Right:
        this.IncrementOption();
        break;
      default:
        return false;
    }
    if ((bool) (UnityEngine.Object) this.uiAudioPlayer)
      this.uiAudioPlayer.PlaySlider();
    return true;
  }

  protected void PointerClickCheckArrows(PointerEventData eventData)
  {
    if ((bool) (UnityEngine.Object) this.leftCursor && this.IsInside(this.leftCursor.gameObject, eventData))
      this.MoveOption(MoveDirection.Left);
    else if ((bool) (UnityEngine.Object) this.rightCursor && this.IsInside(this.rightCursor.gameObject, eventData))
      this.MoveOption(MoveDirection.Right);
    else
      this.MoveOption(MoveDirection.Right);
  }

  private bool IsInside(GameObject obj, PointerEventData eventData)
  {
    RectTransform component = obj.GetComponent<RectTransform>();
    return (bool) (UnityEngine.Object) component && RectTransformUtility.RectangleContainsScreenPoint(component, eventData.position, Camera.main);
  }

  public void SetOptionList(string[] optionList) => this.optionList = optionList;

  public string GetSelectedOptionText()
  {
    return this.localizeText ? Language.Language.Get(this.optionList[this.selectedOptionIndex].ToString(), this.sheetTitle) : this.optionList[this.selectedOptionIndex].ToString();
  }

  public string GetSelectedOptionTextRaw() => this.optionList[this.selectedOptionIndex].ToString();

  public virtual void SetOptionTo(int optionNumber)
  {
    if (optionNumber >= 0 && optionNumber < this.optionList.Length)
    {
      this.selectedOptionIndex = optionNumber;
      this.UpdateText();
    }
    else
      Debug.LogErrorFormat("{0} - Trying to select an option outside the list size (index: {1} listsize: {2})", (object) this.name, (object) optionNumber, (object) this.optionList.Length);
  }

  protected virtual void UpdateText()
  {
    if (this.optionList == null)
      return;
    if (!((UnityEngine.Object) this.optionText != (UnityEngine.Object) null))
      return;
    try
    {
      this.optionText.text = !this.localizeText ? this.optionList[this.selectedOptionIndex].ToString() : Language.Language.Get(this.optionList[this.selectedOptionIndex].ToString(), this.sheetTitle);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"{this.optionText.text} : {this.optionList?.ToString()} : {this.selectedOptionIndex.ToString()} {ex?.ToString()}");
    }
    this.optionText.GetComponent<FixVerticalAlign>().AlignText();
  }

  protected void UpdateSetting()
  {
    if (!(bool) (UnityEngine.Object) this.menuSetting)
      return;
    this.menuSetting.UpdateSetting(this.selectedOptionIndex);
  }

  protected void DecrementOption()
  {
    if (this.selectedOptionIndex > 0)
    {
      --this.selectedOptionIndex;
      if (this.applySettingOn == MenuOptionHorizontal.ApplyOnType.Scroll)
        this.UpdateSetting();
      this.UpdateText();
    }
    else
    {
      if (this.selectedOptionIndex != 0)
        return;
      this.selectedOptionIndex = this.optionList.Length - 1;
      if (this.applySettingOn == MenuOptionHorizontal.ApplyOnType.Scroll)
        this.UpdateSetting();
      this.UpdateText();
    }
  }

  protected void IncrementOption()
  {
    if (this.selectedOptionIndex >= 0 && this.selectedOptionIndex < this.optionList.Length - 1)
    {
      ++this.selectedOptionIndex;
      if (this.applySettingOn == MenuOptionHorizontal.ApplyOnType.Scroll)
        this.UpdateSetting();
      this.UpdateText();
    }
    else
    {
      if (this.selectedOptionIndex != this.optionList.Length - 1)
        return;
      this.selectedOptionIndex = 0;
      if (this.applySettingOn == MenuOptionHorizontal.ApplyOnType.Scroll)
        this.UpdateSetting();
      this.UpdateText();
    }
  }

  public enum ApplyOnType
  {
    Scroll,
    Submit,
  }
}
