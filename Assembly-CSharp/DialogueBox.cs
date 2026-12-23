// Decompiled with JetBrains decompiler
// Type: DialogueBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using TMPro;
using UnityEngine;

#nullable disable
public class DialogueBox : MonoBehaviour
{
  [Header("Conversation Info")]
  public string currentConversation;
  public int currentPage;
  [Header("Typewriter")]
  [Tooltip("Enables the typewriter effect.")]
  public bool useTypeWriter;
  [Range(1f, 100f)]
  public float revealSpeed = 20f;
  private float normalRevealSpeed;
  private TextMeshPro textMesh;
  private PlayMakerFSM proxyFSM;
  private bool typing;
  private bool fastTyping;
  private bool hidden;
  private TMP_PageInfo[] pageInfo;

  private void Start()
  {
    this.textMesh = this.gameObject.GetComponent<TextMeshPro>();
    this.normalRevealSpeed = this.revealSpeed;
    this.HideText();
    this.proxyFSM = FSMUtility.LocateFSM(this.gameObject, "Dialogue Page Control");
    if (!((Object) this.proxyFSM == (Object) null))
      return;
    Debug.LogWarning((object) "DialogueBox: Couldn't find an FSM on this GameObject to use as a proxy, events will not be fired from this dialogue box.");
  }

  public void SetConversation(string convName, string sheetName)
  {
    this.currentConversation = convName;
    this.currentPage = 1;
    this.textMesh.text = Language.Language.Get(convName, sheetName);
    this.textMesh.ForceMeshUpdate();
  }

  public void ShowPage(int pageNum)
  {
    if (pageNum < 1 || pageNum > this.textMesh.textInfo.pageCount)
    {
      this.SendConvEndEvent();
    }
    else
    {
      if (this.hidden)
        this.hidden = false;
      if (this.useTypeWriter)
      {
        if (this.typing)
          this.StopTypewriter();
        this.textMesh.pageToDisplay = pageNum;
        this.currentPage = pageNum;
        this.textMesh.maxVisibleCharacters = this.GetFirstCharIndexOnPage() - 1;
        this.textMesh.text = this.textMesh.text.Replace("<br>", "\n");
        this.StartCoroutine("TypewriteCurrentPage");
      }
      else
      {
        this.textMesh.pageToDisplay = pageNum;
        this.currentPage = pageNum;
        this.textMesh.maxVisibleCharacters = this.GetLastCharIndexOnPage();
        this.SendEndEvent();
      }
    }
  }

  public void ShowNextPage()
  {
    if (this.textMesh.pageToDisplay >= this.textMesh.textInfo.pageCount)
      return;
    this.ShowPage(this.currentPage + 1);
  }

  public void ShowPrevPage()
  {
    if (this.textMesh.pageToDisplay <= 1)
      return;
    this.ShowPage(this.currentPage - 1);
  }

  public void HideText()
  {
    if (this.typing)
      this.StopTypewriter();
    this.textMesh.maxVisibleCharacters = 0;
    this.hidden = true;
  }

  public void StartConversation(string convName, string sheetName)
  {
    this.SetConversation(convName, sheetName);
    this.ShowPage(1);
  }

  private IEnumerator TypewriteCurrentPage()
  {
    if (!this.typing)
    {
      this.InvokeRepeating("ShowNextChar", 0.0f, 1f / this.revealSpeed);
      this.typing = true;
    }
    while (this.typing)
    {
      if (this.textMesh.maxVisibleCharacters >= this.GetLastCharIndexOnPage())
      {
        this.StopTypewriter();
        this.SendEndEvent();
      }
      else
        yield return (object) null;
    }
  }

  private void ShowNextChar() => ++this.textMesh.maxVisibleCharacters;

  private void StopTypewriter()
  {
    this.CancelInvoke("ShowNextChar");
    this.typing = false;
    this.fastTyping = false;
    this.revealSpeed = this.normalRevealSpeed;
  }

  public void SpeedupTypewriter()
  {
    if (!this.typing || this.fastTyping)
      return;
    this.StopTypewriter();
    this.normalRevealSpeed = this.revealSpeed;
    this.revealSpeed = 200f;
    this.fastTyping = true;
    this.StartCoroutine((IEnumerator) this.TypewriteCurrentPage());
  }

  private void RestoreTypewriter() => this.revealSpeed = this.normalRevealSpeed;

  private void SendEndEvent()
  {
    if (this.currentPage == this.textMesh.textInfo.pageCount)
      this.SendConvEndEvent();
    else
      this.SendPageEndEvent();
  }

  private void SendPageEndEvent()
  {
    if (!((Object) this.proxyFSM != (Object) null))
      return;
    this.proxyFSM.SendEvent("PAGE_END");
  }

  private void SendConvEndEvent()
  {
    if (!((Object) this.proxyFSM != (Object) null))
      return;
    this.proxyFSM.SendEvent("CONVERSATION_END");
  }

  private int GetFirstCharIndexOnPage()
  {
    return this.textMesh.textInfo.pageInfo[this.currentPage - 1].firstCharacterIndex + 1;
  }

  private int GetLastCharIndexOnPage()
  {
    return this.textMesh.textInfo.pageInfo[this.currentPage - 1].lastCharacterIndex + 1;
  }

  public void PrintPageInfo()
  {
    Debug.LogFormat("PageInfo: Current Page: {0} Start: {1} End {2}", (object) this.currentPage, (object) this.GetFirstCharIndexOnPage(), (object) this.GetLastCharIndexOnPage());
  }

  public void PrintPageInfoAll()
  {
    Debug.LogFormat("PageInfo: Current conversation {0} contains {1} pages.\n", (object) this.currentConversation, (object) this.textMesh.textInfo.pageCount);
    for (int index = 0; index < this.textMesh.textInfo.pageCount; ++index)
      Debug.LogFormat("[Page {0}] Start/End: {1}/{2}\n", (object) (index + 1), (object) this.textMesh.textInfo.pageInfo[index].firstCharacterIndex, (object) this.textMesh.textInfo.pageInfo[index].lastCharacterIndex);
  }

  public void PrintCurrentConversation()
  {
    Debug.LogFormat("Current conversation set to {0}\nClick this message to see the dialogue for this conversation.\n{1}", (object) this.currentConversation, (object) this.textMesh.text);
  }
}
