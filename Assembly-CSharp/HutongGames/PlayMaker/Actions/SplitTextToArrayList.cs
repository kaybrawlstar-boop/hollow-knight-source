// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SplitTextToArrayList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Split a text asset or string into an arrayList")]
public class SplitTextToArrayList : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("From where to start parsing, leave to 0 to start from the beginning")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("the range of parsing")]
  public FsmInt parseRange;
  [ActionSection("Source")]
  [HutongGames.PlayMaker.Tooltip("Text asset source")]
  public TextAsset textAsset;
  [HutongGames.PlayMaker.Tooltip("Text Asset is ignored if this is set.")]
  public FsmString OrThisString;
  [ActionSection("Split")]
  [HutongGames.PlayMaker.Tooltip("Split")]
  public SplitTextToArrayList.SplitSpecialChars split;
  [HutongGames.PlayMaker.Tooltip("Split is ignored if this value is not empty. Each chars taken in account for split")]
  public FsmString OrThisChar;
  [ActionSection("Value")]
  [HutongGames.PlayMaker.Tooltip("Parse the line as a specific type")]
  public SplitTextToArrayList.ArrayMakerParseStringAs parseAsType;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.startIndex = (FsmInt) null;
    this.parseRange = (FsmInt) null;
    this.textAsset = (TextAsset) null;
    this.split = SplitTextToArrayList.SplitSpecialChars.NewLine;
    this.parseAsType = SplitTextToArrayList.ArrayMakerParseStringAs.String;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.splitText();
    this.Finish();
  }

  public void splitText()
  {
    if (!this.isProxyValid())
      return;
    string text;
    if (this.OrThisString.Value.Length == 0)
    {
      if ((Object) this.textAsset == (Object) null)
        return;
      text = this.textAsset.text;
    }
    else
      text = this.OrThisString.Value;
    this.proxy.arrayList.Clear();
    string[] strArray;
    if (this.OrThisChar.Value.Length == 0)
    {
      char ch = '\n';
      switch (this.split)
      {
        case SplitTextToArrayList.SplitSpecialChars.Tab:
          ch = '\t';
          break;
        case SplitTextToArrayList.SplitSpecialChars.Space:
          ch = ' ';
          break;
      }
      strArray = text.Split(ch);
    }
    else
      strArray = text.Split(this.OrThisChar.Value.ToCharArray());
    int num = this.startIndex.Value;
    int length = strArray.Length;
    if (this.parseRange.Value > 0)
      length = Mathf.Min(length - num, this.parseRange.Value);
    string[] c1 = new string[length];
    int index1 = 0;
    for (int index2 = num; index2 < num + length; ++index2)
    {
      c1[index1] = strArray[index2];
      ++index1;
    }
    if (this.parseAsType == SplitTextToArrayList.ArrayMakerParseStringAs.String)
      this.proxy.arrayList.InsertRange(0, (ICollection) c1);
    else if (this.parseAsType == SplitTextToArrayList.ArrayMakerParseStringAs.Int)
    {
      int[] c2 = new int[c1.Length];
      int index3 = 0;
      foreach (string s in c1)
      {
        int.TryParse(s, out c2[index3]);
        ++index3;
      }
      this.proxy.arrayList.InsertRange(0, (ICollection) c2);
    }
    else
    {
      if (this.parseAsType != SplitTextToArrayList.ArrayMakerParseStringAs.Float)
        return;
      float[] c3 = new float[c1.Length];
      int index4 = 0;
      foreach (string s in c1)
      {
        float.TryParse(s, out c3[index4]);
        ++index4;
      }
      this.proxy.arrayList.InsertRange(0, (ICollection) c3);
    }
  }

  public enum ArrayMakerParseStringAs
  {
    String,
    Int,
    Float,
  }

  public enum SplitSpecialChars
  {
    NewLine,
    Tab,
    Space,
  }
}
