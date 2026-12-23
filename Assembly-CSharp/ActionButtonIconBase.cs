// Decompiled with JetBrains decompiler
// Type: ActionButtonIconBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using TMPro;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (SpriteRenderer))]
public abstract class ActionButtonIconBase : MonoBehaviour
{
  [Header("Optional")]
  [Tooltip("This will update the button skin to reflect the currently active controller at all times.")]
  public bool liveUpdate;
  public TextMeshPro label;
  public TextContainer textContainer;
  protected SpriteRenderer sr;
  private UIButtonSkins uibs;
  private InputHandler ih;
  private float blnkWidth = 1.685f;
  private float blnkHeight = 0.6f;
  private float blnkFontMax = 9.5f;
  private float blnkFontMin = 4f;
  private float sqrWidth = 0.7f;
  private float sqrHeight = 0.8f;
  private float sqrFontMax = 9.5f;
  private float sqrFontMin = 3.35f;
  private float wideWidth = 1.685f;
  private float wideHeight = 0.7f;
  private float wideFontMax = 9.5f;
  private float wideFontMin = 4f;

  public event ActionButtonIconBase.IconUpdateEvent OnIconUpdate;

  public abstract HeroActionButton Action { get; }

  private void Awake()
  {
    this.sr = this.GetComponent<SpriteRenderer>();
    this.uibs = UIManager.instance.uiButtonSkins;
  }

  protected virtual void OnEnable()
  {
    if ((Object) this.ih == (Object) null)
      this.ih = GameManager.instance.inputHandler;
    if ((Object) this.ih != (Object) null)
      this.ih.RefreshActiveControllerEvent += new InputHandler.ActiveControllerSwitch(this.RefreshController);
    this.RefreshButtonIcon();
  }

  protected virtual void OnDisable()
  {
    if (!((Object) this.ih != (Object) null))
      return;
    this.ih.RefreshActiveControllerEvent -= new InputHandler.ActiveControllerSwitch(this.RefreshController);
  }

  protected void GetButtonIcon(HeroActionButton actionButton)
  {
    ButtonSkin buttonSkinFor = this.uibs.GetButtonSkinFor(actionButton);
    if (buttonSkinFor == null)
    {
      Debug.LogError((object) ("Couldn't get button skin for " + actionButton.ToString()), (Object) this);
    }
    else
    {
      this.sr.sprite = buttonSkinFor.sprite;
      if ((Object) this.textContainer != (Object) null)
      {
        if (buttonSkinFor.skinType == ButtonSkinType.BLANK)
        {
          this.textContainer.width = this.blnkWidth;
          this.textContainer.height = this.blnkHeight;
        }
        else if (buttonSkinFor.skinType == ButtonSkinType.SQUARE)
        {
          this.textContainer.width = this.sqrWidth;
          this.textContainer.height = this.sqrHeight;
        }
        else if (buttonSkinFor.skinType == ButtonSkinType.WIDE)
        {
          this.textContainer.width = this.wideWidth;
          this.textContainer.height = this.wideHeight;
        }
      }
      if ((Object) this.label != (Object) null)
      {
        if (buttonSkinFor.skinType == ButtonSkinType.BLANK)
        {
          this.label.fontSizeMin = this.blnkFontMin;
          this.label.fontSizeMax = this.blnkFontMax;
        }
        else if (buttonSkinFor.skinType == ButtonSkinType.SQUARE)
        {
          this.label.fontSizeMin = this.sqrFontMin;
          this.label.fontSizeMax = this.sqrFontMax;
        }
        else if (buttonSkinFor.skinType == ButtonSkinType.WIDE)
        {
          this.label.fontSizeMin = this.wideFontMin;
          this.label.fontSizeMax = this.wideFontMax;
        }
        this.label.text = buttonSkinFor.symbol;
      }
      if (this.OnIconUpdate == null)
        return;
      this.OnIconUpdate();
    }
  }

  public void RefreshController()
  {
    if (!this.liveUpdate)
      return;
    this.RefreshButtonIcon();
  }

  public void RefreshButtonIcon() => this.GetButtonIcon(this.Action);

  public delegate void IconUpdateEvent();
}
