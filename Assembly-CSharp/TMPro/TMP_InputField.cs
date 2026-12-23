// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_InputField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

[AddComponentMenu("UI/TextMeshPro - Input Field", 11)]
public class TMP_InputField : 
  Selectable,
  IUpdateSelectedHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IDragHandler,
  IEndDragHandler,
  IPointerClickHandler,
  ISubmitHandler,
  ICanvasElement
{
  protected TouchScreenKeyboard m_Keyboard;
  private static readonly char[] kSeparators = new char[6]
  {
    ' ',
    '.',
    ',',
    '\t',
    '\r',
    '\n'
  };
  [SerializeField]
  protected RectTransform m_TextViewport;
  [SerializeField]
  protected TMP_Text m_TextComponent;
  protected RectTransform m_TextComponentRectTransform;
  [SerializeField]
  protected Graphic m_Placeholder;
  [SerializeField]
  private TMP_InputField.ContentType m_ContentType;
  [SerializeField]
  private TMP_InputField.InputType m_InputType;
  [SerializeField]
  private char m_AsteriskChar = '*';
  [SerializeField]
  private TouchScreenKeyboardType m_KeyboardType;
  [SerializeField]
  private TMP_InputField.LineType m_LineType;
  [SerializeField]
  private bool m_HideMobileInput;
  [SerializeField]
  private TMP_InputField.CharacterValidation m_CharacterValidation;
  [SerializeField]
  private int m_CharacterLimit;
  [SerializeField]
  private TMP_InputField.SubmitEvent m_OnEndEdit = new TMP_InputField.SubmitEvent();
  [SerializeField]
  private TMP_InputField.SubmitEvent m_OnSubmit = new TMP_InputField.SubmitEvent();
  [SerializeField]
  private TMP_InputField.SubmitEvent m_OnFocusLost = new TMP_InputField.SubmitEvent();
  [SerializeField]
  private TMP_InputField.OnChangeEvent m_OnValueChanged = new TMP_InputField.OnChangeEvent();
  [SerializeField]
  private TMP_InputField.OnValidateInput m_OnValidateInput;
  [SerializeField]
  private Color m_CaretColor = new Color(0.196078435f, 0.196078435f, 0.196078435f, 1f);
  [SerializeField]
  private bool m_CustomCaretColor;
  [SerializeField]
  private Color m_SelectionColor = new Color(0.65882355f, 0.807843149f, 1f, 0.7529412f);
  [SerializeField]
  protected string m_Text = string.Empty;
  [SerializeField]
  [Range(0.0f, 4f)]
  private float m_CaretBlinkRate = 0.85f;
  [SerializeField]
  [Range(1f, 5f)]
  private int m_CaretWidth = 1;
  [SerializeField]
  private bool m_ReadOnly;
  [SerializeField]
  private bool m_RichText = true;
  protected int m_StringPosition;
  protected int m_StringSelectPosition;
  protected int m_CaretPosition;
  protected int m_CaretSelectPosition;
  private RectTransform caretRectTrans;
  protected UIVertex[] m_CursorVerts;
  private CanvasRenderer m_CachedInputRenderer;
  [NonSerialized]
  protected Mesh m_Mesh;
  private bool m_AllowInput;
  private bool m_HasLostFocus;
  private bool m_ShouldActivateNextUpdate;
  private bool m_UpdateDrag;
  private bool m_DragPositionOutOfBounds;
  private const float kHScrollSpeed = 0.05f;
  private const float kVScrollSpeed = 0.1f;
  protected bool m_CaretVisible;
  private Coroutine m_BlinkCoroutine;
  private float m_BlinkStartTime;
  protected int m_DrawStart;
  protected int m_DrawEnd;
  private Coroutine m_DragCoroutine;
  private string m_OriginalText = "";
  private bool m_WasCanceled;
  private bool m_HasDoneFocusTransition;
  private bool m_isLastKeyBackspace;
  private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";
  private bool isCaretInsideTag;
  private Event m_ProcessingEvent = new Event();

  protected TMP_InputField()
  {
  }

  protected Mesh mesh
  {
    get
    {
      if ((UnityEngine.Object) this.m_Mesh == (UnityEngine.Object) null)
        this.m_Mesh = new Mesh();
      return this.m_Mesh;
    }
  }

  public bool shouldHideMobileInput
  {
    set => SetPropertyUtility.SetStruct<bool>(ref this.m_HideMobileInput, value);
    get
    {
      switch (Application.platform)
      {
        case RuntimePlatform.IPhonePlayer:
        case RuntimePlatform.Android:
        case RuntimePlatform.BlackBerryPlayer:
        case RuntimePlatform.TizenPlayer:
          return this.m_HideMobileInput;
        default:
          return true;
      }
    }
  }

  public string text
  {
    get => this.m_Text;
    set
    {
      if (this.text == value)
        return;
      this.m_Text = value;
      if (this.m_Keyboard != null)
        this.m_Keyboard.text = this.m_Text;
      if (this.m_StringPosition > this.m_Text.Length)
        this.m_StringPosition = this.m_StringSelectPosition = this.m_Text.Length;
      this.SendOnValueChangedAndUpdateLabel();
    }
  }

  public bool isFocused => this.m_AllowInput;

  public float caretBlinkRate
  {
    get => this.m_CaretBlinkRate;
    set
    {
      if (!SetPropertyUtility.SetStruct<float>(ref this.m_CaretBlinkRate, value) || !this.m_AllowInput)
        return;
      this.SetCaretActive();
    }
  }

  public int caretWidth
  {
    get => this.m_CaretWidth;
    set
    {
      if (!SetPropertyUtility.SetStruct<int>(ref this.m_CaretWidth, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public RectTransform textViewport
  {
    get => this.m_TextViewport;
    set => SetPropertyUtility.SetClass<RectTransform>(ref this.m_TextViewport, value);
  }

  public TMP_Text textComponent
  {
    get => this.m_TextComponent;
    set => SetPropertyUtility.SetClass<TMP_Text>(ref this.m_TextComponent, value);
  }

  public Graphic placeholder
  {
    get => this.m_Placeholder;
    set => SetPropertyUtility.SetClass<Graphic>(ref this.m_Placeholder, value);
  }

  public Color caretColor
  {
    get => !this.customCaretColor ? this.textComponent.color : this.m_CaretColor;
    set
    {
      if (!SetPropertyUtility.SetColor(ref this.m_CaretColor, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public bool customCaretColor
  {
    get => this.m_CustomCaretColor;
    set
    {
      if (this.m_CustomCaretColor == value)
        return;
      this.m_CustomCaretColor = value;
      this.MarkGeometryAsDirty();
    }
  }

  public Color selectionColor
  {
    get => this.m_SelectionColor;
    set
    {
      if (!SetPropertyUtility.SetColor(ref this.m_SelectionColor, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public TMP_InputField.SubmitEvent onEndEdit
  {
    get => this.m_OnEndEdit;
    set => SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnEndEdit, value);
  }

  public TMP_InputField.SubmitEvent onSubmit
  {
    get => this.m_OnSubmit;
    set => SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnSubmit, value);
  }

  public TMP_InputField.SubmitEvent onFocusLost
  {
    get => this.m_OnFocusLost;
    set => SetPropertyUtility.SetClass<TMP_InputField.SubmitEvent>(ref this.m_OnFocusLost, value);
  }

  public TMP_InputField.OnChangeEvent onValueChanged
  {
    get => this.m_OnValueChanged;
    set
    {
      SetPropertyUtility.SetClass<TMP_InputField.OnChangeEvent>(ref this.m_OnValueChanged, value);
    }
  }

  public TMP_InputField.OnValidateInput onValidateInput
  {
    get => this.m_OnValidateInput;
    set
    {
      SetPropertyUtility.SetClass<TMP_InputField.OnValidateInput>(ref this.m_OnValidateInput, value);
    }
  }

  public int characterLimit
  {
    get => this.m_CharacterLimit;
    set
    {
      if (!SetPropertyUtility.SetStruct<int>(ref this.m_CharacterLimit, Math.Max(0, value)))
        return;
      this.UpdateLabel();
    }
  }

  public TMP_InputField.ContentType contentType
  {
    get => this.m_ContentType;
    set
    {
      if (!SetPropertyUtility.SetStruct<TMP_InputField.ContentType>(ref this.m_ContentType, value))
        return;
      this.EnforceContentType();
    }
  }

  public TMP_InputField.LineType lineType
  {
    get => this.m_LineType;
    set
    {
      if (SetPropertyUtility.SetStruct<TMP_InputField.LineType>(ref this.m_LineType, value))
        this.SetTextComponentWrapMode();
      this.SetToCustomIfContentTypeIsNot(TMP_InputField.ContentType.Standard, TMP_InputField.ContentType.Autocorrected);
    }
  }

  public TMP_InputField.InputType inputType
  {
    get => this.m_InputType;
    set
    {
      if (!SetPropertyUtility.SetStruct<TMP_InputField.InputType>(ref this.m_InputType, value))
        return;
      this.SetToCustom();
    }
  }

  public TouchScreenKeyboardType keyboardType
  {
    get => this.m_KeyboardType;
    set
    {
      if (!SetPropertyUtility.SetStruct<TouchScreenKeyboardType>(ref this.m_KeyboardType, value))
        return;
      this.SetToCustom();
    }
  }

  public TMP_InputField.CharacterValidation characterValidation
  {
    get => this.m_CharacterValidation;
    set
    {
      if (!SetPropertyUtility.SetStruct<TMP_InputField.CharacterValidation>(ref this.m_CharacterValidation, value))
        return;
      this.SetToCustom();
    }
  }

  public bool readOnly
  {
    get => this.m_ReadOnly;
    set => this.m_ReadOnly = value;
  }

  public bool richText
  {
    get => this.m_RichText;
    set
    {
      this.m_RichText = value;
      this.SetTextComponentRichTextMode();
    }
  }

  public bool multiLine
  {
    get
    {
      return this.m_LineType == TMP_InputField.LineType.MultiLineNewline || this.lineType == TMP_InputField.LineType.MultiLineSubmit;
    }
  }

  public char asteriskChar
  {
    get => this.m_AsteriskChar;
    set
    {
      if (!SetPropertyUtility.SetStruct<char>(ref this.m_AsteriskChar, value))
        return;
      this.UpdateLabel();
    }
  }

  public bool wasCanceled => this.m_WasCanceled;

  protected void ClampPos(ref int pos)
  {
    if (pos < 0)
    {
      pos = 0;
    }
    else
    {
      if (pos <= this.text.Length)
        return;
      pos = this.text.Length;
    }
  }

  protected int caretPositionInternal
  {
    get => this.m_CaretPosition + Input.compositionString.Length;
    set
    {
      this.m_CaretPosition = value;
      this.ClampPos(ref this.m_CaretPosition);
    }
  }

  protected int stringPositionInternal
  {
    get => this.m_StringPosition + Input.compositionString.Length;
    set
    {
      this.m_StringPosition = value;
      this.ClampPos(ref this.m_StringPosition);
    }
  }

  protected int caretSelectPositionInternal
  {
    get => this.m_CaretSelectPosition + Input.compositionString.Length;
    set
    {
      this.m_CaretSelectPosition = value;
      this.ClampPos(ref this.m_CaretSelectPosition);
    }
  }

  protected int stringSelectPositionInternal
  {
    get => this.m_StringSelectPosition + Input.compositionString.Length;
    set
    {
      this.m_StringSelectPosition = value;
      this.ClampPos(ref this.m_StringSelectPosition);
    }
  }

  private bool hasSelection => this.stringPositionInternal != this.stringSelectPositionInternal;

  public int caretPosition
  {
    get => this.m_StringSelectPosition + Input.compositionString.Length;
    set
    {
      this.selectionAnchorPosition = value;
      this.selectionFocusPosition = value;
    }
  }

  public int selectionAnchorPosition
  {
    get
    {
      this.m_StringPosition = this.GetStringIndexFromCaretPosition(this.m_CaretPosition);
      return this.m_StringPosition + Input.compositionString.Length;
    }
    set
    {
      if (Input.compositionString.Length != 0)
        return;
      this.m_CaretPosition = value;
      this.ClampPos(ref this.m_CaretPosition);
    }
  }

  public int selectionFocusPosition
  {
    get
    {
      this.m_StringSelectPosition = this.GetStringIndexFromCaretPosition(this.m_CaretSelectPosition);
      return this.m_StringSelectPosition + Input.compositionString.Length;
    }
    set
    {
      if (Input.compositionString.Length != 0)
        return;
      this.m_CaretSelectPosition = value;
      this.ClampPos(ref this.m_CaretSelectPosition);
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    if (this.m_Text == null)
      this.m_Text = string.Empty;
    this.m_DrawStart = 0;
    this.m_DrawEnd = this.m_Text.Length;
    if ((UnityEngine.Object) this.m_CachedInputRenderer != (UnityEngine.Object) null)
      this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, (Texture) Texture2D.whiteTexture);
    if (!((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null))
      return;
    this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
    this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
    this.UpdateLabel();
  }

  protected override void OnDisable()
  {
    this.m_BlinkCoroutine = (Coroutine) null;
    this.DeactivateInputField();
    if ((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null)
    {
      this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
      this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
    }
    CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild((ICanvasElement) this);
    if ((UnityEngine.Object) this.m_CachedInputRenderer != (UnityEngine.Object) null)
      this.m_CachedInputRenderer.Clear();
    if ((UnityEngine.Object) this.m_Mesh != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_Mesh);
    this.m_Mesh = (Mesh) null;
    base.OnDisable();
  }

  private IEnumerator CaretBlink()
  {
    this.m_CaretVisible = true;
    yield return (object) null;
    while (this.isFocused && (double) this.m_CaretBlinkRate > 0.0)
    {
      float num = 1f / this.m_CaretBlinkRate;
      bool flag = ((double) Time.unscaledTime - (double) this.m_BlinkStartTime) % (double) num < (double) num / 2.0;
      if (this.m_CaretVisible != flag)
      {
        this.m_CaretVisible = flag;
        if (!this.hasSelection)
          this.MarkGeometryAsDirty();
      }
      yield return (object) null;
    }
    this.m_BlinkCoroutine = (Coroutine) null;
  }

  private void SetCaretVisible()
  {
    if (!this.m_AllowInput)
      return;
    this.m_CaretVisible = true;
    this.m_BlinkStartTime = Time.unscaledTime;
    this.SetCaretActive();
  }

  private void SetCaretActive()
  {
    if (!this.m_AllowInput)
      return;
    if ((double) this.m_CaretBlinkRate > 0.0)
    {
      if (this.m_BlinkCoroutine != null)
        return;
      this.m_BlinkCoroutine = this.StartCoroutine((IEnumerator) this.CaretBlink());
    }
    else
      this.m_CaretVisible = true;
  }

  protected void OnFocus() => this.SelectAll();

  protected void SelectAll()
  {
    this.stringPositionInternal = this.text.Length;
    this.stringSelectPositionInternal = 0;
  }

  public void MoveTextEnd(bool shift)
  {
    int length = this.text.Length;
    if (shift)
    {
      this.stringSelectPositionInternal = length;
    }
    else
    {
      this.stringPositionInternal = length;
      this.stringSelectPositionInternal = this.stringPositionInternal;
    }
    this.UpdateLabel();
  }

  public void MoveTextStart(bool shift)
  {
    int num = 0;
    if (shift)
    {
      this.stringSelectPositionInternal = num;
    }
    else
    {
      this.stringPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal;
    }
    this.UpdateLabel();
  }

  private static string clipboard
  {
    get => GUIUtility.systemCopyBuffer;
    set => GUIUtility.systemCopyBuffer = value;
  }

  private bool InPlaceEditing() => !TouchScreenKeyboard.isSupported;

  protected virtual void LateUpdate()
  {
    if (this.m_ShouldActivateNextUpdate)
    {
      if (!this.isFocused)
      {
        this.ActivateInputFieldInternal();
        this.m_ShouldActivateNextUpdate = false;
        return;
      }
      this.m_ShouldActivateNextUpdate = false;
    }
    if (this.InPlaceEditing() || !this.isFocused)
      return;
    this.AssignPositioningIfNeeded();
    if (this.m_Keyboard == null || !this.m_Keyboard.active)
    {
      if (this.m_Keyboard != null)
      {
        if (!this.m_ReadOnly)
          this.text = this.m_Keyboard.text;
        if (this.m_Keyboard.wasCanceled)
          this.m_WasCanceled = true;
      }
      this.OnDeselect((BaseEventData) null);
    }
    else
    {
      string text = this.m_Keyboard.text;
      if (this.m_Text != text)
      {
        if (this.m_ReadOnly)
        {
          this.m_Keyboard.text = this.m_Text;
        }
        else
        {
          this.m_Text = "";
          for (int index = 0; index < text.Length; ++index)
          {
            char ch = text[index];
            switch (ch)
            {
              case '\u0003':
              case '\r':
                ch = '\n';
                break;
            }
            if (this.onValidateInput != null)
              ch = this.onValidateInput(this.m_Text, this.m_Text.Length, ch);
            else if (this.characterValidation != TMP_InputField.CharacterValidation.None)
              ch = this.Validate(this.m_Text, this.m_Text.Length, ch);
            if (this.lineType == TMP_InputField.LineType.MultiLineSubmit && ch == '\n')
            {
              this.m_Keyboard.text = this.m_Text;
              this.OnDeselect((BaseEventData) null);
              return;
            }
            if (ch != char.MinValue)
              this.m_Text += ch.ToString();
          }
          if (this.characterLimit > 0 && this.m_Text.Length > this.characterLimit)
            this.m_Text = this.m_Text.Substring(0, this.characterLimit);
          this.stringPositionInternal = this.stringSelectPositionInternal = this.m_Text.Length;
          if (this.m_Text != text)
            this.m_Keyboard.text = this.m_Text;
          this.SendOnValueChangedAndUpdateLabel();
        }
      }
      if (!this.m_Keyboard.done)
        return;
      if (this.m_Keyboard.wasCanceled)
        this.m_WasCanceled = true;
      this.OnDeselect((BaseEventData) null);
    }
  }

  protected int GetCharacterIndexFromPosition(Vector2 pos) => 0;

  private bool MayDrag(PointerEventData eventData)
  {
    return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left && (UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null && this.m_Keyboard == null;
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.m_UpdateDrag = true;
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    CaretPosition cursor;
    int indexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, (Vector3) eventData.position, eventData.pressEventCamera, out cursor);
    switch (cursor)
    {
      case CaretPosition.Left:
        this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(indexFromPosition);
        break;
      case CaretPosition.Right:
        this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(indexFromPosition) + 1;
        break;
    }
    this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    this.MarkGeometryAsDirty();
    this.m_DragPositionOutOfBounds = !RectTransformUtility.RectangleContainsScreenPoint(this.textViewport, eventData.position, eventData.pressEventCamera);
    if (this.m_DragPositionOutOfBounds && this.m_DragCoroutine == null)
      this.m_DragCoroutine = this.StartCoroutine((IEnumerator) this.MouseDragOutsideRect(eventData));
    eventData.Use();
  }

  private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
  {
    while (this.m_UpdateDrag && this.m_DragPositionOutOfBounds)
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(this.textViewport, eventData.position, eventData.pressEventCamera, out localPoint);
      Rect rect = this.textViewport.rect;
      if (this.multiLine)
      {
        if ((double) localPoint.y > (double) rect.yMax)
          this.MoveUp(true, true);
        else if ((double) localPoint.y < (double) rect.yMin)
          this.MoveDown(true, true);
      }
      else if ((double) localPoint.x < (double) rect.xMin)
        this.MoveLeft(true, false);
      else if ((double) localPoint.x > (double) rect.xMax)
        this.MoveRight(true, false);
      this.UpdateLabel();
      yield return (object) new WaitForSeconds(this.multiLine ? 0.1f : 0.05f);
    }
    this.m_DragCoroutine = (Coroutine) null;
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.m_UpdateDrag = false;
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    EventSystem.current.SetSelectedGameObject(this.gameObject, (BaseEventData) eventData);
    bool allowInput = this.m_AllowInput;
    base.OnPointerDown(eventData);
    if (!this.InPlaceEditing() && (this.m_Keyboard == null || !this.m_Keyboard.active))
    {
      this.OnSelect((BaseEventData) eventData);
    }
    else
    {
      if (allowInput)
      {
        CaretPosition cursor;
        int indexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, (Vector3) eventData.position, eventData.pressEventCamera, out cursor);
        switch (cursor)
        {
          case CaretPosition.Left:
            this.stringPositionInternal = this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(indexFromPosition);
            break;
          case CaretPosition.Right:
            this.stringPositionInternal = this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(indexFromPosition) + 1;
            break;
        }
        this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
      }
      this.UpdateLabel();
      eventData.Use();
    }
  }

  protected TMP_InputField.EditState KeyPressed(Event evt)
  {
    EventModifiers modifiers = evt.modifiers;
    RuntimePlatform platform = Application.platform;
    bool ctrl = (platform == RuntimePlatform.OSXEditor ? 1 : (platform == RuntimePlatform.OSXPlayer ? 1 : 0)) != 0 ? (modifiers & EventModifiers.Command) != 0 : (modifiers & EventModifiers.Control) != 0;
    bool shift = (modifiers & EventModifiers.Shift) != 0;
    bool flag1 = (modifiers & EventModifiers.Alt) != 0;
    bool flag2 = ctrl && !flag1 && !shift;
    switch (evt.keyCode)
    {
      case KeyCode.Backspace:
        this.Backspace();
        return TMP_InputField.EditState.Continue;
      case KeyCode.Return:
      case KeyCode.KeypadEnter:
        if (this.lineType != TMP_InputField.LineType.MultiLineNewline)
          return TMP_InputField.EditState.Finish;
        break;
      case KeyCode.Escape:
        this.m_WasCanceled = true;
        return TMP_InputField.EditState.Finish;
      case KeyCode.A:
        if (flag2)
        {
          this.SelectAll();
          return TMP_InputField.EditState.Continue;
        }
        break;
      case KeyCode.C:
        if (flag2)
        {
          TMP_InputField.clipboard = this.inputType == TMP_InputField.InputType.Password ? "" : this.GetSelectedString();
          return TMP_InputField.EditState.Continue;
        }
        break;
      case KeyCode.V:
        if (flag2)
        {
          this.Append(TMP_InputField.clipboard);
          return TMP_InputField.EditState.Continue;
        }
        break;
      case KeyCode.X:
        if (flag2)
        {
          TMP_InputField.clipboard = this.inputType == TMP_InputField.InputType.Password ? "" : this.GetSelectedString();
          this.Delete();
          this.SendOnValueChangedAndUpdateLabel();
          return TMP_InputField.EditState.Continue;
        }
        break;
      case KeyCode.Delete:
        this.ForwardSpace();
        return TMP_InputField.EditState.Continue;
      case KeyCode.UpArrow:
        this.MoveUp(shift);
        return TMP_InputField.EditState.Continue;
      case KeyCode.DownArrow:
        this.MoveDown(shift);
        return TMP_InputField.EditState.Continue;
      case KeyCode.RightArrow:
        this.MoveRight(shift, ctrl);
        return TMP_InputField.EditState.Continue;
      case KeyCode.LeftArrow:
        this.MoveLeft(shift, ctrl);
        return TMP_InputField.EditState.Continue;
      case KeyCode.Home:
        this.MoveTextStart(shift);
        return TMP_InputField.EditState.Continue;
      case KeyCode.End:
        this.MoveTextEnd(shift);
        return TMP_InputField.EditState.Continue;
    }
    char ch = evt.character;
    if (!this.multiLine && (ch == '\t' || ch == '\r' || ch == '\n'))
      return TMP_InputField.EditState.Continue;
    if (ch == '\r' || ch == '\u0003')
      ch = '\n';
    if (this.IsValidChar(ch))
      this.Append(ch);
    if (ch == char.MinValue && Input.compositionString.Length > 0)
      this.UpdateLabel();
    return TMP_InputField.EditState.Continue;
  }

  private bool IsValidChar(char c)
  {
    switch (c)
    {
      case '\t':
      case '\n':
        return true;
      case '\u007F':
        return false;
      default:
        return this.m_TextComponent.font.HasCharacter(c, true);
    }
  }

  public void ProcessEvent(Event e)
  {
    int num = (int) this.KeyPressed(e);
  }

  public virtual void OnUpdateSelected(BaseEventData eventData)
  {
    if (!this.isFocused)
      return;
    bool flag = false;
    while (Event.PopEvent(this.m_ProcessingEvent))
    {
      if (this.m_ProcessingEvent.rawType == EventType.KeyDown)
      {
        flag = true;
        if (this.KeyPressed(this.m_ProcessingEvent) == TMP_InputField.EditState.Finish)
        {
          this.DeactivateInputField();
          break;
        }
      }
      switch (this.m_ProcessingEvent.type)
      {
        case EventType.ValidateCommand:
        case EventType.ExecuteCommand:
          switch (this.m_ProcessingEvent.commandName)
          {
            case "SelectAll":
              this.SelectAll();
              flag = true;
              continue;
            default:
              continue;
          }
        default:
          continue;
      }
    }
    if (flag)
      this.UpdateLabel();
    eventData.Use();
  }

  private string GetSelectedString()
  {
    if (!this.hasSelection)
      return "";
    int startIndex = this.stringPositionInternal;
    int num1 = this.stringSelectPositionInternal;
    if (startIndex > num1)
    {
      int num2 = startIndex;
      startIndex = num1;
      num1 = num2;
    }
    return this.text.Substring(startIndex, num1 - startIndex);
  }

  private int FindtNextWordBegin()
  {
    if (this.stringSelectPositionInternal + 1 >= this.text.Length)
      return this.text.Length;
    int num = this.text.IndexOfAny(TMP_InputField.kSeparators, this.stringSelectPositionInternal + 1);
    return num != -1 ? num + 1 : this.text.Length;
  }

  private void MoveRight(bool shift, bool ctrl)
  {
    if (this.hasSelection && !shift)
    {
      this.stringPositionInternal = this.stringSelectPositionInternal = Mathf.Max(this.stringPositionInternal, this.stringSelectPositionInternal);
      this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    else
    {
      int positionInternal = this.caretSelectPositionInternal;
      int num = !ctrl ? this.stringSelectPositionInternal + 1 : this.FindtNextWordBegin();
      if (shift)
      {
        this.stringSelectPositionInternal = num;
        this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      else
      {
        this.stringSelectPositionInternal = this.stringPositionInternal = num;
        this.caretSelectPositionInternal = this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      this.isCaretInsideTag = positionInternal == this.caretSelectPositionInternal;
      Debug.Log((object) ("Caret is " + (this.isCaretInsideTag ? " [Inside Tag]" : " [Not Inside Tag]")));
    }
  }

  private int FindtPrevWordBegin()
  {
    if (this.stringSelectPositionInternal - 2 < 0)
      return 0;
    int num = this.text.LastIndexOfAny(TMP_InputField.kSeparators, this.stringSelectPositionInternal - 2);
    return num != -1 ? num + 1 : 0;
  }

  private void MoveLeft(bool shift, bool ctrl)
  {
    if (this.hasSelection && !shift)
    {
      this.stringPositionInternal = this.stringSelectPositionInternal = Mathf.Min(this.stringPositionInternal, this.stringSelectPositionInternal);
      this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    else
    {
      int positionInternal = this.caretSelectPositionInternal;
      int num = !ctrl ? this.stringSelectPositionInternal - 1 : this.FindtPrevWordBegin();
      if (shift)
      {
        this.stringSelectPositionInternal = num;
        this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      else
      {
        this.stringSelectPositionInternal = this.stringPositionInternal = num;
        this.caretSelectPositionInternal = this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      this.isCaretInsideTag = positionInternal == this.caretSelectPositionInternal;
      Debug.Log((object) ("Caret is " + (this.isCaretInsideTag ? " [Inside Tag]" : " [Not Inside Tag]")));
    }
  }

  private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      --originalPos;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = (int) tmpCharacterInfo1.lineNumber;
    if (lineNumber - 1 < 0)
      return !goToFirstChar ? originalPos : 0;
    int num1 = this.m_TextComponent.textInfo.lineInfo[lineNumber].firstCharacterIndex - 1;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber - 1].firstCharacterIndex; firstCharacterIndex < num1; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float num2 = (float) (((double) tmpCharacterInfo1.origin - (double) tmpCharacterInfo2.origin) / ((double) tmpCharacterInfo2.xAdvance - (double) tmpCharacterInfo2.origin));
      if ((double) num2 >= 0.0 && (double) num2 <= 1.0)
        return (double) num2 < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
    }
    return num1;
  }

  private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      return this.text.Length;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = (int) tmpCharacterInfo1.lineNumber;
    if (lineNumber + 1 >= this.m_TextComponent.textInfo.lineCount)
      return !goToLastChar ? originalPos : this.m_TextComponent.textInfo.characterCount - 1;
    int lastCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].lastCharacterIndex;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].firstCharacterIndex; firstCharacterIndex < lastCharacterIndex; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float num = (float) (((double) tmpCharacterInfo1.origin - (double) tmpCharacterInfo2.origin) / ((double) tmpCharacterInfo2.xAdvance - (double) tmpCharacterInfo2.origin));
      if ((double) num >= 0.0 && (double) num <= 1.0)
        return (double) num < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
    }
    return lastCharacterIndex;
  }

  private void MoveDown(bool shift) => this.MoveDown(shift, true);

  private void MoveDown(bool shift, bool goToLastChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Max(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num = this.multiLine ? this.LineDownCharacterPosition(this.caretSelectPositionInternal, goToLastChar) : this.text.Length;
    if (shift)
    {
      this.caretSelectPositionInternal = num;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
  }

  private void MoveUp(bool shift) => this.MoveUp(shift, true);

  private void MoveUp(bool shift, bool goToFirstChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Min(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num = this.multiLine ? this.LineUpCharacterPosition(this.caretSelectPositionInternal, goToFirstChar) : 0;
    if (shift)
    {
      this.caretSelectPositionInternal = num;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
  }

  private void Delete()
  {
    if (this.m_ReadOnly || this.stringPositionInternal == this.stringSelectPositionInternal)
      return;
    if (this.stringPositionInternal < this.stringSelectPositionInternal)
    {
      this.m_Text = this.text.Substring(0, this.stringPositionInternal) + this.text.Substring(this.stringSelectPositionInternal, this.text.Length - this.stringSelectPositionInternal);
      this.stringSelectPositionInternal = this.stringPositionInternal;
    }
    else
    {
      this.m_Text = this.text.Substring(0, this.stringSelectPositionInternal) + this.text.Substring(this.stringPositionInternal, this.text.Length - this.stringPositionInternal);
      this.stringPositionInternal = this.stringSelectPositionInternal;
    }
  }

  private void ForwardSpace()
  {
    if (this.m_ReadOnly)
      return;
    if (this.hasSelection)
    {
      this.Delete();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else
    {
      if (this.stringPositionInternal >= this.text.Length)
        return;
      this.m_Text = this.text.Remove(this.stringPositionInternal, 1);
      this.SendOnValueChangedAndUpdateLabel();
    }
  }

  private void Backspace()
  {
    if (this.m_ReadOnly)
      return;
    if (this.hasSelection)
    {
      this.Delete();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else
    {
      if (this.stringPositionInternal <= 0)
        return;
      this.m_Text = this.text.Remove(this.stringPositionInternal - 1, 1);
      this.stringSelectPositionInternal = --this.stringPositionInternal;
      this.m_isLastKeyBackspace = true;
      this.SendOnValueChangedAndUpdateLabel();
    }
  }

  private void Insert(char c)
  {
    if (this.m_ReadOnly)
      return;
    string str = c.ToString();
    this.Delete();
    if (this.characterLimit > 0 && this.text.Length >= this.characterLimit)
      return;
    this.m_Text = this.text.Insert(this.m_StringPosition, str);
    this.stringSelectPositionInternal = (this.stringPositionInternal += str.Length);
    this.SendOnValueChanged();
  }

  private void SendOnValueChangedAndUpdateLabel()
  {
    this.SendOnValueChanged();
    this.UpdateLabel();
  }

  private void SendOnValueChanged()
  {
    if (this.onValueChanged == null)
      return;
    this.onValueChanged.Invoke(this.text);
  }

  protected void SendOnSubmit()
  {
    if (this.onEndEdit == null)
      return;
    this.onEndEdit.Invoke(this.m_Text);
  }

  protected void SendOnFocusLost()
  {
    if (this.onFocusLost == null)
      return;
    this.onFocusLost.Invoke(this.m_Text);
  }

  protected virtual void Append(string input)
  {
    if (this.m_ReadOnly || !this.InPlaceEditing())
      return;
    int index = 0;
    for (int length = input.Length; index < length; ++index)
    {
      char input1 = input[index];
      if (input1 >= ' ' || input1 == '\t' || input1 == '\r' || input1 == '\n' || input1 == '\n')
        this.Append(input1);
    }
  }

  protected virtual void Append(char input)
  {
    if (this.m_ReadOnly || !this.InPlaceEditing())
      return;
    if (this.onValidateInput != null)
      input = this.onValidateInput(this.text, this.stringPositionInternal, input);
    else if (this.characterValidation != TMP_InputField.CharacterValidation.None)
      input = this.Validate(this.text, this.stringPositionInternal, input);
    if (input == char.MinValue)
      return;
    this.Insert(input);
  }

  protected void UpdateLabel()
  {
    if (!((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null) || !((UnityEngine.Object) this.m_TextComponent.font != (UnityEngine.Object) null))
      return;
    string str1 = Input.compositionString.Length <= 0 ? this.text : this.text.Substring(0, this.m_StringPosition) + Input.compositionString + this.text.Substring(this.m_StringPosition);
    string str2 = this.inputType != TMP_InputField.InputType.Password ? str1 : new string(this.asteriskChar, str1.Length);
    bool flag = string.IsNullOrEmpty(str1);
    if ((UnityEngine.Object) this.m_Placeholder != (UnityEngine.Object) null)
      this.m_Placeholder.enabled = flag;
    if (!this.m_AllowInput)
    {
      this.m_DrawStart = 0;
      this.m_DrawEnd = this.m_Text.Length;
    }
    if (!flag)
      this.SetCaretVisible();
    this.m_TextComponent.text = str2 + "\u200B";
    this.MarkGeometryAsDirty();
  }

  private int GetCaretPositionFromStringIndex(int stringIndex)
  {
    int characterCount = this.m_TextComponent.textInfo.characterCount;
    for (int positionFromStringIndex = 0; positionFromStringIndex < characterCount; ++positionFromStringIndex)
    {
      if ((int) this.m_TextComponent.textInfo.characterInfo[positionFromStringIndex].index >= stringIndex)
        return positionFromStringIndex;
    }
    return characterCount;
  }

  private int GetStringIndexFromCaretPosition(int caretPosition)
  {
    return (int) this.m_TextComponent.textInfo.characterInfo[caretPosition].index;
  }

  public void ForceLabelUpdate() => this.UpdateLabel();

  private void MarkGeometryAsDirty()
  {
    CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild((ICanvasElement) this);
  }

  public virtual void Rebuild(CanvasUpdate update)
  {
    if (update != CanvasUpdate.LatePreRender)
      return;
    this.UpdateGeometry();
  }

  public virtual void LayoutComplete()
  {
  }

  public virtual void GraphicUpdateComplete()
  {
  }

  private void UpdateGeometry()
  {
    if (!this.shouldHideMobileInput)
      return;
    if ((UnityEngine.Object) this.m_CachedInputRenderer == (UnityEngine.Object) null && (UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null)
    {
      GameObject gameObject = new GameObject(this.transform.name + " Input Caret");
      gameObject.hideFlags = HideFlags.DontSave;
      gameObject.transform.SetParent(this.m_TextComponent.transform.parent);
      gameObject.transform.SetAsFirstSibling();
      gameObject.layer = this.gameObject.layer;
      this.caretRectTrans = gameObject.AddComponent<RectTransform>();
      this.m_CachedInputRenderer = gameObject.AddComponent<CanvasRenderer>();
      this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, (Texture) Texture2D.whiteTexture);
      gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
      this.AssignPositioningIfNeeded();
    }
    if ((UnityEngine.Object) this.m_CachedInputRenderer == (UnityEngine.Object) null)
      return;
    this.OnFillVBO(this.mesh);
    this.m_CachedInputRenderer.SetMesh(this.mesh);
  }

  private void AssignPositioningIfNeeded()
  {
    if (!((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null) || !((UnityEngine.Object) this.caretRectTrans != (UnityEngine.Object) null) || !(this.caretRectTrans.localPosition != this.m_TextComponent.rectTransform.localPosition) && !(this.caretRectTrans.localRotation != this.m_TextComponent.rectTransform.localRotation) && !(this.caretRectTrans.localScale != this.m_TextComponent.rectTransform.localScale) && !(this.caretRectTrans.anchorMin != this.m_TextComponent.rectTransform.anchorMin) && !(this.caretRectTrans.anchorMax != this.m_TextComponent.rectTransform.anchorMax) && !(this.caretRectTrans.anchoredPosition != this.m_TextComponent.rectTransform.anchoredPosition) && !(this.caretRectTrans.sizeDelta != this.m_TextComponent.rectTransform.sizeDelta) && !(this.caretRectTrans.pivot != this.m_TextComponent.rectTransform.pivot))
      return;
    this.caretRectTrans.localPosition = this.m_TextComponent.rectTransform.localPosition;
    this.caretRectTrans.localRotation = this.m_TextComponent.rectTransform.localRotation;
    this.caretRectTrans.localScale = this.m_TextComponent.rectTransform.localScale;
    this.caretRectTrans.anchorMin = this.m_TextComponent.rectTransform.anchorMin;
    this.caretRectTrans.anchorMax = this.m_TextComponent.rectTransform.anchorMax;
    this.caretRectTrans.anchoredPosition = this.m_TextComponent.rectTransform.anchoredPosition;
    this.caretRectTrans.sizeDelta = this.m_TextComponent.rectTransform.sizeDelta;
    this.caretRectTrans.pivot = this.m_TextComponent.rectTransform.pivot;
  }

  private void OnFillVBO(Mesh vbo)
  {
    using (VertexHelper vbo1 = new VertexHelper())
    {
      if (!this.isFocused)
      {
        vbo1.FillMesh(vbo);
      }
      else
      {
        if (!this.hasSelection)
          this.GenerateCaret(vbo1, Vector2.zero);
        else
          this.GenerateHightlight(vbo1, Vector2.zero);
        vbo1.FillMesh(vbo);
      }
    }
  }

  private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
  {
    if (!this.m_CaretVisible)
      return;
    if (this.m_CursorVerts == null)
      this.CreateCursorVerts();
    float caretWidth = (float) this.m_CaretWidth;
    int characterCount = this.m_TextComponent.textInfo.characterCount;
    Vector2 startPosition = Vector2.zero;
    this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
    TMP_CharacterInfo tmpCharacterInfo;
    float num;
    if (this.caretPositionInternal == 0)
    {
      tmpCharacterInfo = this.m_TextComponent.textInfo.characterInfo[0];
      startPosition = new Vector2(tmpCharacterInfo.origin, tmpCharacterInfo.descender);
      num = tmpCharacterInfo.ascender - tmpCharacterInfo.descender;
    }
    else if (this.caretPositionInternal < characterCount)
    {
      tmpCharacterInfo = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal];
      startPosition = new Vector2(tmpCharacterInfo.origin, tmpCharacterInfo.descender);
      num = tmpCharacterInfo.ascender - tmpCharacterInfo.descender;
    }
    else
    {
      tmpCharacterInfo = this.m_TextComponent.textInfo.characterInfo[characterCount - 1];
      startPosition = new Vector2(tmpCharacterInfo.xAdvance, tmpCharacterInfo.descender);
      num = tmpCharacterInfo.ascender - tmpCharacterInfo.descender;
    }
    this.AdjustRectTransformRelativeToViewport(startPosition, num, tmpCharacterInfo.isVisible);
    float y1 = startPosition.y + num;
    float y2 = y1 - Mathf.Min(num, this.m_TextComponent.rectTransform.rect.height);
    this.m_CursorVerts[0].position = new Vector3(startPosition.x, y2, 0.0f);
    this.m_CursorVerts[1].position = new Vector3(startPosition.x, y1, 0.0f);
    this.m_CursorVerts[2].position = new Vector3(startPosition.x + caretWidth, y1, 0.0f);
    this.m_CursorVerts[3].position = new Vector3(startPosition.x + caretWidth, y2, 0.0f);
    this.m_CursorVerts[0].color = (Color32) this.caretColor;
    this.m_CursorVerts[1].color = (Color32) this.caretColor;
    this.m_CursorVerts[2].color = (Color32) this.caretColor;
    this.m_CursorVerts[3].color = (Color32) this.caretColor;
    vbo.AddUIVertexQuad(this.m_CursorVerts);
    int height = Screen.height;
    startPosition.y = (float) height - startPosition.y;
    Input.compositionCursorPos = startPosition;
  }

  private void CreateCursorVerts()
  {
    this.m_CursorVerts = new UIVertex[4];
    for (int index = 0; index < this.m_CursorVerts.Length; ++index)
    {
      this.m_CursorVerts[index] = UIVertex.simpleVert;
      this.m_CursorVerts[index].uv0 = (Vector4) Vector2.zero;
    }
  }

  private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset)
  {
    TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
    this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
    this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    int positionInternal = this.stringPositionInternal;
    string str1 = positionInternal.ToString();
    positionInternal = this.stringSelectPositionInternal;
    string str2 = positionInternal.ToString();
    Debug.Log((object) $"StringPosition:{str1}  StringSelectPosition:{str2}");
    Vector2 startPosition;
    float height;
    if (this.caretSelectPositionInternal < textInfo.characterCount)
    {
      startPosition = new Vector2(textInfo.characterInfo[this.caretSelectPositionInternal].origin, textInfo.characterInfo[this.caretSelectPositionInternal].descender);
      height = textInfo.characterInfo[this.caretSelectPositionInternal].ascender - textInfo.characterInfo[this.caretSelectPositionInternal].descender;
    }
    else
    {
      startPosition = new Vector2(textInfo.characterInfo[this.caretSelectPositionInternal - 1].xAdvance, textInfo.characterInfo[this.caretSelectPositionInternal - 1].descender);
      height = textInfo.characterInfo[this.caretSelectPositionInternal - 1].ascender - textInfo.characterInfo[this.caretSelectPositionInternal - 1].descender;
    }
    this.AdjustRectTransformRelativeToViewport(startPosition, height, true);
    int index1 = Mathf.Max(0, this.caretPositionInternal);
    int num1 = Mathf.Max(0, this.caretSelectPositionInternal);
    if (index1 > num1)
    {
      int num2 = index1;
      index1 = num1;
      num1 = num2;
    }
    int num3 = num1 - 1;
    int lineNumber = (int) textInfo.characterInfo[index1].lineNumber;
    int lastCharacterIndex = textInfo.lineInfo[lineNumber].lastCharacterIndex;
    UIVertex simpleVert = UIVertex.simpleVert with
    {
      uv0 = (Vector4) Vector2.zero,
      color = (Color32) this.selectionColor
    };
    for (int index2 = index1; index2 <= num3 && index2 < textInfo.characterCount; ++index2)
    {
      if (index2 == lastCharacterIndex || index2 == num3)
      {
        TMP_CharacterInfo tmpCharacterInfo1 = textInfo.characterInfo[index1];
        TMP_CharacterInfo tmpCharacterInfo2 = textInfo.characterInfo[index2];
        Vector2 vector2_1 = new Vector2(tmpCharacterInfo1.origin, tmpCharacterInfo1.ascender);
        Vector2 vector2_2 = new Vector2(tmpCharacterInfo2.xAdvance, tmpCharacterInfo2.descender);
        Vector2 min = this.m_TextViewport.rect.min;
        Vector2 max = this.m_TextViewport.rect.max;
        float num4 = this.m_TextComponent.rectTransform.anchoredPosition.x + vector2_1.x - min.x;
        if ((double) num4 < 0.0)
          vector2_1.x -= num4;
        float num5 = this.m_TextComponent.rectTransform.anchoredPosition.y + vector2_2.y - min.y;
        if ((double) num5 < 0.0)
          vector2_2.y -= num5;
        float num6 = max.x - (this.m_TextComponent.rectTransform.anchoredPosition.x + vector2_2.x);
        if ((double) num6 < 0.0)
          vector2_2.x += num6;
        float num7 = max.y - (this.m_TextComponent.rectTransform.anchoredPosition.y + vector2_1.y);
        if ((double) num7 < 0.0)
          vector2_1.y += num7;
        if ((double) this.m_TextComponent.rectTransform.anchoredPosition.y + (double) vector2_1.y >= (double) min.y && (double) this.m_TextComponent.rectTransform.anchoredPosition.y + (double) vector2_2.y <= (double) max.y)
        {
          int currentVertCount = vbo.currentVertCount;
          simpleVert.position = new Vector3(vector2_1.x, vector2_2.y, 0.0f);
          vbo.AddVert(simpleVert);
          simpleVert.position = new Vector3(vector2_2.x, vector2_2.y, 0.0f);
          vbo.AddVert(simpleVert);
          simpleVert.position = new Vector3(vector2_2.x, vector2_1.y, 0.0f);
          vbo.AddVert(simpleVert);
          simpleVert.position = new Vector3(vector2_1.x, vector2_1.y, 0.0f);
          vbo.AddVert(simpleVert);
          vbo.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
          vbo.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
        }
        index1 = index2 + 1;
        ++lineNumber;
        if (lineNumber < textInfo.lineCount)
          lastCharacterIndex = textInfo.lineInfo[lineNumber].lastCharacterIndex;
      }
    }
  }

  private void AdjustRectTransformRelativeToViewport(
    Vector2 startPosition,
    float height,
    bool isCharVisible)
  {
    float xMin = this.m_TextViewport.rect.xMin;
    float xMax = this.m_TextViewport.rect.xMax;
    float x = xMax - (this.m_TextComponent.rectTransform.anchoredPosition.x + startPosition.x + this.m_TextComponent.margin.z);
    if ((double) x < 0.0 && (!this.multiLine || this.multiLine & isCharVisible))
    {
      this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(x, 0.0f);
      this.AssignPositioningIfNeeded();
    }
    float num1 = this.m_TextComponent.rectTransform.anchoredPosition.x + startPosition.x - this.m_TextComponent.margin.x - xMin;
    if ((double) num1 < 0.0)
    {
      this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(-num1, 0.0f);
      this.AssignPositioningIfNeeded();
    }
    if (this.m_LineType != TMP_InputField.LineType.SingleLine)
    {
      float y1 = this.m_TextViewport.rect.yMax - (this.m_TextComponent.rectTransform.anchoredPosition.y + startPosition.y + height);
      if ((double) y1 < -9.9999997473787516E-05)
      {
        this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(0.0f, y1);
        this.AssignPositioningIfNeeded();
      }
      float y2 = this.m_TextComponent.rectTransform.anchoredPosition.y + startPosition.y - this.m_TextViewport.rect.yMin;
      if ((double) y2 < 0.0)
      {
        this.m_TextComponent.rectTransform.anchoredPosition -= new Vector2(0.0f, y2);
        this.AssignPositioningIfNeeded();
      }
    }
    if (!this.m_isLastKeyBackspace)
      return;
    float num2 = this.m_TextComponent.rectTransform.anchoredPosition.x + this.m_TextComponent.textInfo.characterInfo[0].origin - this.m_TextComponent.margin.x;
    float num3 = this.m_TextComponent.rectTransform.anchoredPosition.x + this.m_TextComponent.textInfo.characterInfo[this.m_TextComponent.textInfo.characterCount - 1].origin + this.m_TextComponent.margin.z;
    if ((double) this.m_TextComponent.rectTransform.anchoredPosition.x + (double) startPosition.x <= (double) xMin + 9.9999997473787516E-05)
    {
      if ((double) num2 < (double) xMin)
      {
        this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(Mathf.Min((float) (((double) xMax - (double) xMin) / 2.0), xMin - num2), 0.0f);
        this.AssignPositioningIfNeeded();
      }
    }
    else if ((double) num3 < (double) xMax && (double) num2 < (double) xMin)
    {
      this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(Mathf.Min(xMax - num3, xMin - num2), 0.0f);
      this.AssignPositioningIfNeeded();
    }
    this.m_isLastKeyBackspace = false;
  }

  protected char Validate(string text, int pos, char ch)
  {
    if (this.characterValidation == TMP_InputField.CharacterValidation.None || !this.enabled)
      return ch;
    if (this.characterValidation == TMP_InputField.CharacterValidation.Integer || this.characterValidation == TMP_InputField.CharacterValidation.Decimal)
    {
      int num = pos != 0 || text.Length <= 0 ? 0 : (text[0] == '-' ? 1 : 0);
      bool flag = this.stringPositionInternal == 0 || this.stringSelectPositionInternal == 0;
      if (num == 0 && (ch >= '0' && ch <= '9' || ch == '-' && pos == 0 | flag || ch == '.' && this.characterValidation == TMP_InputField.CharacterValidation.Decimal && !text.Contains(".")))
        return ch;
    }
    else if (this.characterValidation == TMP_InputField.CharacterValidation.Alphanumeric)
    {
      if (ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9')
        return ch;
    }
    else if (this.characterValidation == TMP_InputField.CharacterValidation.Name)
    {
      char ch1 = text.Length > 0 ? text[Mathf.Clamp(pos, 0, text.Length - 1)] : ' ';
      char ch2 = text.Length > 0 ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n';
      if (char.IsLetter(ch))
      {
        if (char.IsLower(ch) && ch1 == ' ')
          return char.ToUpper(ch);
        return char.IsUpper(ch) && ch1 != ' ' && ch1 != '\'' ? char.ToLower(ch) : ch;
      }
      switch (ch)
      {
        case ' ':
          if (ch1 != ' ' && ch1 != '\'' && ch2 != ' ' && ch2 != '\'')
            return ch;
          break;
        case '\'':
          if (ch1 != ' ' && ch1 != '\'' && ch2 != '\'' && !text.Contains("'"))
            return ch;
          break;
      }
    }
    else if (this.characterValidation == TMP_InputField.CharacterValidation.EmailAddress)
    {
      if (ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9' || ch == '@' && text.IndexOf('@') == -1 || "!#$%&'*+-/=?^_`{|}~".IndexOf(ch) != -1)
        return ch;
      if (ch == '.')
      {
        int num = text.Length > 0 ? (int) text[Mathf.Clamp(pos, 0, text.Length - 1)] : 32 /*0x20*/;
        char ch3 = text.Length > 0 ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n';
        if (num != 46 && ch3 != '.')
          return ch;
      }
    }
    return char.MinValue;
  }

  public void ActivateInputField()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null || (UnityEngine.Object) this.m_TextComponent.font == (UnityEngine.Object) null || !this.IsActive() || !this.IsInteractable())
      return;
    if (this.isFocused && this.m_Keyboard != null && !this.m_Keyboard.active)
    {
      this.m_Keyboard.active = true;
      this.m_Keyboard.text = this.m_Text;
    }
    this.m_HasLostFocus = false;
    this.m_ShouldActivateNextUpdate = true;
  }

  private void ActivateInputFieldInternal()
  {
    if ((UnityEngine.Object) EventSystem.current == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) this.gameObject)
      EventSystem.current.SetSelectedGameObject(this.gameObject);
    if (TouchScreenKeyboard.isSupported)
    {
      if (Input.touchSupported)
        TouchScreenKeyboard.hideInput = this.shouldHideMobileInput;
      this.m_Keyboard = this.inputType == TMP_InputField.InputType.Password ? TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, false, this.multiLine, true) : TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, this.inputType == TMP_InputField.InputType.AutoCorrect, this.multiLine);
      this.MoveTextEnd(false);
    }
    else
    {
      Input.imeCompositionMode = IMECompositionMode.On;
      this.OnFocus();
    }
    this.m_AllowInput = true;
    this.m_OriginalText = this.text;
    this.m_WasCanceled = false;
    this.SetCaretVisible();
    this.UpdateLabel();
  }

  public override void OnSelect(BaseEventData eventData)
  {
    Debug.Log((object) "OnSelect()");
    base.OnSelect(eventData);
    this.ActivateInputField();
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.ActivateInputField();
  }

  public void DeactivateInputField()
  {
    if (!this.m_AllowInput)
      return;
    this.m_HasDoneFocusTransition = false;
    this.m_AllowInput = false;
    if ((UnityEngine.Object) this.m_Placeholder != (UnityEngine.Object) null)
      this.m_Placeholder.enabled = string.IsNullOrEmpty(this.m_Text);
    if ((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null && this.IsInteractable())
    {
      if (this.m_WasCanceled)
        this.text = this.m_OriginalText;
      if (this.m_Keyboard != null)
      {
        this.m_Keyboard.active = false;
        this.m_Keyboard = (TouchScreenKeyboard) null;
      }
      this.m_StringPosition = this.m_StringSelectPosition = 0;
      this.m_TextComponent.rectTransform.localPosition = Vector3.zero;
      if ((UnityEngine.Object) this.caretRectTrans != (UnityEngine.Object) null)
        this.caretRectTrans.localPosition = Vector3.zero;
      this.SendOnSubmit();
      if (this.m_HasLostFocus)
        this.SendOnFocusLost();
      Input.imeCompositionMode = IMECompositionMode.Auto;
    }
    this.MarkGeometryAsDirty();
  }

  public override void OnDeselect(BaseEventData eventData)
  {
    Debug.Log((object) "OnDeselect()");
    this.m_HasLostFocus = true;
    this.DeactivateInputField();
    base.OnDeselect(eventData);
  }

  public virtual void OnSubmit(BaseEventData eventData)
  {
    Debug.Log((object) "OnSubmit()");
    if (!this.IsActive() || !this.IsInteractable() || this.isFocused)
      return;
    this.m_ShouldActivateNextUpdate = true;
  }

  private void EnforceContentType()
  {
    switch (this.contentType)
    {
      case TMP_InputField.ContentType.Standard:
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
        break;
      case TMP_InputField.ContentType.Autocorrected:
        this.m_InputType = TMP_InputField.InputType.AutoCorrect;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
        break;
      case TMP_InputField.ContentType.IntegerNumber:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.Integer;
        break;
      case TMP_InputField.ContentType.DecimalNumber:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.Decimal;
        break;
      case TMP_InputField.ContentType.Alphanumeric:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.ASCIICapable;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.Alphanumeric;
        break;
      case TMP_InputField.ContentType.Name:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.Name;
        break;
      case TMP_InputField.ContentType.EmailAddress:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.EmailAddress;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.EmailAddress;
        break;
      case TMP_InputField.ContentType.Password:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Password;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.None;
        break;
      case TMP_InputField.ContentType.Pin:
        this.m_LineType = TMP_InputField.LineType.SingleLine;
        this.m_TextComponent.enableWordWrapping = false;
        this.m_InputType = TMP_InputField.InputType.Password;
        this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
        this.m_CharacterValidation = TMP_InputField.CharacterValidation.Integer;
        break;
    }
  }

  private void SetTextComponentWrapMode()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null)
      return;
    if (this.m_LineType == TMP_InputField.LineType.SingleLine)
      this.m_TextComponent.enableWordWrapping = false;
    else
      this.m_TextComponent.enableWordWrapping = true;
  }

  private void SetTextComponentRichTextMode()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null)
      return;
    this.m_TextComponent.richText = this.m_RichText;
  }

  private void SetToCustomIfContentTypeIsNot(
    params TMP_InputField.ContentType[] allowedContentTypes)
  {
    if (this.contentType == TMP_InputField.ContentType.Custom)
      return;
    for (int index = 0; index < allowedContentTypes.Length; ++index)
    {
      if (this.contentType == allowedContentTypes[index])
        return;
    }
    this.contentType = TMP_InputField.ContentType.Custom;
  }

  private void SetToCustom()
  {
    if (this.contentType == TMP_InputField.ContentType.Custom)
      return;
    this.contentType = TMP_InputField.ContentType.Custom;
  }

  protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
  {
    if (this.m_HasDoneFocusTransition)
      state = Selectable.SelectionState.Highlighted;
    else if (state == Selectable.SelectionState.Pressed)
      this.m_HasDoneFocusTransition = true;
    base.DoStateTransition(state, instant);
  }

  [SpecialName]
  Transform ICanvasElement.get_transform() => this.transform;

  public enum ContentType
  {
    Standard,
    Autocorrected,
    IntegerNumber,
    DecimalNumber,
    Alphanumeric,
    Name,
    EmailAddress,
    Password,
    Pin,
    Custom,
  }

  public enum InputType
  {
    Standard,
    AutoCorrect,
    Password,
  }

  public enum CharacterValidation
  {
    None,
    Integer,
    Decimal,
    Alphanumeric,
    Name,
    EmailAddress,
  }

  public enum LineType
  {
    SingleLine,
    MultiLineSubmit,
    MultiLineNewline,
  }

  public delegate char OnValidateInput(string text, int charIndex, char addedChar);

  [Serializable]
  public class SubmitEvent : UnityEvent<string>
  {
  }

  [Serializable]
  public class OnChangeEvent : UnityEvent<string>
  {
  }

  protected enum EditState
  {
    Continue,
    Finish,
  }
}
