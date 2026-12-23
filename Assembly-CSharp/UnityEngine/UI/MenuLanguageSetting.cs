// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.MenuLanguageSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using HKMenu;
using Language;
using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

public class MenuLanguageSetting : 
  MenuOptionHorizontal,
  IMoveHandler,
  IEventSystemHandler,
  IMenuOptionListSetting,
  IPointerClickHandler
{
  private SupportedLanguages[] langs;
  private GameSettings gs;
  public FixVerticalAlign textAligner;

  private void OnEnable()
  {
    this.RefreshControls();
    this.UpdateAlpha();
  }

  public void UpdateAlpha()
  {
    CanvasGroup component = this.GetComponent<CanvasGroup>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    if (!this.interactable)
      component.alpha = 0.5f;
    else
      component.alpha = 1f;
  }

  public new void OnMove(AxisEventData move)
  {
    if (!this.interactable)
      return;
    if (this.MoveOption(move.moveDir))
      this.UpdateLanguageSetting();
    else
      base.OnMove(move);
  }

  public new void OnPointerClick(PointerEventData eventData)
  {
    if (!this.interactable)
      return;
    this.PointerClickCheckArrows(eventData);
    this.UpdateLanguageSetting();
  }

  public static Rect RectTransformToScreenSpace(RectTransform transform)
  {
    Vector2 vector2 = Vector2.Scale(transform.rect.size, (Vector2) transform.lossyScale);
    return new Rect(transform.position.x, (float) Screen.height - transform.position.y, vector2.x, vector2.y);
  }

  public void RefreshControls()
  {
    this.RefreshAvailableLanguages();
    this.RefreshCurrentIndex();
    this.PushUpdateOptionList();
    this.UpdateText();
  }

  private void UpdateLanguageSetting()
  {
    GameManager.instance.gameSettings.gameLanguage = this.langs[this.selectedOptionIndex];
    Language.Language.SwitchLanguage((LanguageCode) this.langs[this.selectedOptionIndex]);
    this.gm.RefreshLocalization();
    UIManager.instance.RefreshAchievementsList();
    this.UpdateText();
  }

  private void RefreshAvailableLanguages()
  {
    if (GameManager.instance.gameConfig.hideLanguageOption)
      this.langs = Enum.GetValues(typeof (TestingLanguages)) as SupportedLanguages[];
    else
      this.langs = Enum.GetValues(typeof (SupportedLanguages)) as SupportedLanguages[];
  }

  public void RefreshCurrentIndex()
  {
    bool flag = false;
    string str = Language.Language.CurrentLanguage().ToString();
    for (int index = 0; index < this.langs.Length; ++index)
    {
      if (str == this.langs[index].ToString())
      {
        this.selectedOptionIndex = index;
        flag = true;
      }
    }
    if (flag)
      return;
    Debug.LogError((object) "Couldn't find currently active language");
  }

  public void PushUpdateOptionList()
  {
    string[] optionList = new string[this.langs.Length];
    for (int index = 0; index < this.langs.Length; ++index)
      optionList[index] = this.langs[index].ToString();
    this.SetOptionList(optionList);
  }

  protected override void UpdateText()
  {
    if (this.optionList == null)
      return;
    if (!((UnityEngine.Object) this.optionText != (UnityEngine.Object) null))
      return;
    try
    {
      this.optionText.text = Language.Language.Get("LANG_" + this.optionList[this.selectedOptionIndex].ToString(), this.sheetTitle);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"{this.optionText.text} : {this.optionList?.ToString()} : {this.selectedOptionIndex.ToString()} {ex?.ToString()}");
    }
    this.optionText.GetComponent<FixVerticalAlign>().AlignText();
  }
}
