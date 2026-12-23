// Decompiled with JetBrains decompiler
// Type: INIParser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class INIParser
{
  public int error;
  private object m_Lock = new object();
  private string m_FileName;
  private string m_iniString;
  private bool m_AutoFlush;
  private Dictionary<string, Dictionary<string, string>> m_Sections = new Dictionary<string, Dictionary<string, string>>();
  private Dictionary<string, Dictionary<string, string>> m_Modified = new Dictionary<string, Dictionary<string, string>>();
  private bool m_CacheModified;

  public string FileName => this.m_FileName;

  public string iniString => this.m_iniString;

  public void Open(string path)
  {
    this.m_FileName = path;
    if (File.Exists(this.m_FileName))
    {
      this.m_iniString = File.ReadAllText(this.m_FileName);
    }
    else
    {
      File.Create(this.m_FileName).Close();
      this.m_iniString = "";
    }
    this.Initialize(this.m_iniString, false);
  }

  public void Open(TextAsset name)
  {
    if ((UnityEngine.Object) name == (UnityEngine.Object) null)
    {
      this.error = 1;
      this.m_iniString = "";
      this.m_FileName = (string) null;
      this.Initialize(this.m_iniString, false);
    }
    else
    {
      this.m_FileName = Application.persistentDataPath + name.name;
      this.m_iniString = !File.Exists(this.m_FileName) ? name.text : File.ReadAllText(this.m_FileName);
      this.Initialize(this.m_iniString, false);
    }
  }

  public void OpenFromString(string str)
  {
    this.m_FileName = (string) null;
    this.Initialize(str, false);
  }

  public override string ToString() => this.m_iniString;

  private void Initialize(string iniString, bool AutoFlush)
  {
    this.m_iniString = iniString;
    this.m_AutoFlush = AutoFlush;
    this.Refresh();
  }

  public void Close()
  {
    lock (this.m_Lock)
    {
      this.PerformFlush();
      this.m_FileName = (string) null;
      this.m_iniString = (string) null;
    }
  }

  private string ParseSectionName(string Line)
  {
    if (!Line.StartsWith("["))
      return (string) null;
    if (!Line.EndsWith("]"))
      return (string) null;
    return Line.Length < 3 ? (string) null : Line.Substring(1, Line.Length - 2);
  }

  private bool ParseKeyValuePair(string Line, ref string Key, ref string Value)
  {
    int length1;
    if ((length1 = Line.IndexOf('=')) <= 0)
      return false;
    int length2 = Line.Length - length1 - 1;
    Key = Line.Substring(0, length1).Trim();
    if (Key.Length <= 0)
      return false;
    Value = length2 > 0 ? Line.Substring(length1 + 1, length2).Trim() : "";
    return true;
  }

  private bool isComment(string Line)
  {
    string Key = (string) null;
    string str = (string) null;
    return this.ParseSectionName(Line) == null && !this.ParseKeyValuePair(Line, ref Key, ref str);
  }

  private void Refresh()
  {
    lock (this.m_Lock)
    {
      StringReader stringReader = (StringReader) null;
      try
      {
        this.m_Sections.Clear();
        this.m_Modified.Clear();
        stringReader = new StringReader(this.m_iniString);
        Dictionary<string, string> dictionary = (Dictionary<string, string>) null;
        string Key = (string) null;
        string str1 = (string) null;
        string str2;
        while ((str2 = stringReader.ReadLine()) != null)
        {
          string Line = str2.Trim();
          string sectionName = this.ParseSectionName(Line);
          if (sectionName != null)
          {
            if (this.m_Sections.ContainsKey(sectionName))
            {
              dictionary = (Dictionary<string, string>) null;
            }
            else
            {
              dictionary = new Dictionary<string, string>();
              this.m_Sections.Add(sectionName, dictionary);
            }
          }
          else if (dictionary != null && this.ParseKeyValuePair(Line, ref Key, ref str1) && !dictionary.ContainsKey(Key))
            dictionary.Add(Key, str1);
        }
      }
      finally
      {
        stringReader?.Close();
      }
    }
  }

  private void PerformFlush()
  {
    if (!this.m_CacheModified)
      return;
    this.m_CacheModified = false;
    StringWriter stringWriter = new StringWriter();
    try
    {
      Dictionary<string, string> dictionary1 = (Dictionary<string, string>) null;
      Dictionary<string, string> dictionary2 = (Dictionary<string, string>) null;
      StringReader stringReader = (StringReader) null;
      try
      {
        stringReader = new StringReader(this.m_iniString);
        string Key1 = (string) null;
        string str1 = (string) null;
        bool flag1 = true;
        bool flag2 = false;
        string Key2 = (string) null;
        string str2 = (string) null;
        while (flag1)
        {
          string Line = stringReader.ReadLine();
          flag1 = Line != null;
          bool flag3;
          string key1;
          if (flag1)
          {
            flag3 = true;
            Line = Line.Trim();
            key1 = this.ParseSectionName(Line);
          }
          else
          {
            flag3 = false;
            key1 = (string) null;
          }
          if (key1 != null || !flag1)
          {
            if (dictionary1 != null && dictionary1.Count > 0)
            {
              StringBuilder stringBuilder = stringWriter.GetStringBuilder();
              while (stringBuilder[stringBuilder.Length - 1] == '\n' || stringBuilder[stringBuilder.Length - 1] == '\r')
                --stringBuilder.Length;
              stringWriter.WriteLine();
              foreach (string key2 in dictionary1.Keys)
              {
                if (dictionary1.TryGetValue(key2, out str1))
                {
                  stringWriter.Write(key2);
                  stringWriter.Write('=');
                  stringWriter.WriteLine(str1);
                }
              }
              stringWriter.WriteLine();
              dictionary1.Clear();
            }
            if (flag1 && !this.m_Modified.TryGetValue(key1, out dictionary1))
              dictionary1 = (Dictionary<string, string>) null;
          }
          else if (dictionary1 != null && this.ParseKeyValuePair(Line, ref Key1, ref str1) && dictionary1.TryGetValue(Key1, out str1))
          {
            flag3 = false;
            dictionary1.Remove(Key1);
            stringWriter.Write(Key1);
            stringWriter.Write('=');
            stringWriter.WriteLine(str1);
          }
          if (flag3)
          {
            if (key1 != null)
            {
              if (!this.m_Sections.ContainsKey(key1))
              {
                flag2 = true;
                dictionary2 = (Dictionary<string, string>) null;
              }
              else
              {
                flag2 = false;
                this.m_Sections.TryGetValue(key1, out dictionary2);
              }
            }
            else if (dictionary2 != null && this.ParseKeyValuePair(Line, ref Key2, ref str2))
              flag2 = !dictionary2.ContainsKey(Key2);
          }
          if (flag3 && !this.isComment(Line) && !flag2)
            stringWriter.WriteLine(Line);
        }
        stringReader.Close();
        stringReader = (StringReader) null;
      }
      finally
      {
        stringReader?.Close();
      }
      foreach (KeyValuePair<string, Dictionary<string, string>> keyValuePair1 in this.m_Modified)
      {
        Dictionary<string, string> dictionary3 = keyValuePair1.Value;
        if (dictionary3.Count > 0)
        {
          stringWriter.WriteLine();
          stringWriter.Write('[');
          stringWriter.Write(keyValuePair1.Key);
          stringWriter.WriteLine(']');
          foreach (KeyValuePair<string, string> keyValuePair2 in dictionary3)
          {
            stringWriter.Write(keyValuePair2.Key);
            stringWriter.Write('=');
            stringWriter.WriteLine(keyValuePair2.Value);
          }
          dictionary3.Clear();
        }
      }
      this.m_Modified.Clear();
      this.m_iniString = stringWriter.ToString();
      stringWriter.Close();
      stringWriter = (StringWriter) null;
      if (this.m_FileName == null)
        return;
      File.WriteAllText(this.m_FileName, this.m_iniString);
    }
    finally
    {
      stringWriter?.Close();
    }
  }

  public bool IsSectionExists(string SectionName) => this.m_Sections.ContainsKey(SectionName);

  public bool IsKeyExists(string SectionName, string Key)
  {
    if (!this.m_Sections.ContainsKey(SectionName))
      return false;
    Dictionary<string, string> dictionary;
    this.m_Sections.TryGetValue(SectionName, out dictionary);
    return dictionary.ContainsKey(Key);
  }

  public void SectionDelete(string SectionName)
  {
    if (!this.IsSectionExists(SectionName))
      return;
    lock (this.m_Lock)
    {
      this.m_CacheModified = true;
      this.m_Sections.Remove(SectionName);
      this.m_Modified.Remove(SectionName);
      if (!this.m_AutoFlush)
        return;
      this.PerformFlush();
    }
  }

  public void KeyDelete(string SectionName, string Key)
  {
    if (!this.IsKeyExists(SectionName, Key))
      return;
    lock (this.m_Lock)
    {
      this.m_CacheModified = true;
      Dictionary<string, string> dictionary;
      this.m_Sections.TryGetValue(SectionName, out dictionary);
      dictionary.Remove(Key);
      if (this.m_Modified.TryGetValue(SectionName, out dictionary))
        dictionary.Remove(SectionName);
      if (!this.m_AutoFlush)
        return;
      this.PerformFlush();
    }
  }

  public string ReadValue(string SectionName, string Key, string DefaultValue)
  {
    lock (this.m_Lock)
    {
      Dictionary<string, string> dictionary;
      string str;
      return !this.m_Sections.TryGetValue(SectionName, out dictionary) || !dictionary.TryGetValue(Key, out str) ? DefaultValue : str;
    }
  }

  public void WriteValue(string SectionName, string Key, string Value)
  {
    lock (this.m_Lock)
    {
      this.m_CacheModified = true;
      Dictionary<string, string> dictionary;
      if (!this.m_Sections.TryGetValue(SectionName, out dictionary))
      {
        dictionary = new Dictionary<string, string>();
        this.m_Sections.Add(SectionName, dictionary);
      }
      if (dictionary.ContainsKey(Key))
        dictionary.Remove(Key);
      dictionary.Add(Key, Value);
      if (!this.m_Modified.TryGetValue(SectionName, out dictionary))
      {
        dictionary = new Dictionary<string, string>();
        this.m_Modified.Add(SectionName, dictionary);
      }
      if (dictionary.ContainsKey(Key))
        dictionary.Remove(Key);
      dictionary.Add(Key, Value);
      if (!this.m_AutoFlush)
        return;
      this.PerformFlush();
    }
  }

  private string EncodeByteArray(byte[] Value)
  {
    if (Value == null)
      return (string) null;
    StringBuilder stringBuilder = new StringBuilder();
    foreach (byte num in Value)
    {
      string str = Convert.ToString(num, 16 /*0x10*/);
      int length = str.Length;
      if (length > 2)
      {
        stringBuilder.Append(str.Substring(length - 2, 2));
      }
      else
      {
        if (length < 2)
          stringBuilder.Append("0");
        stringBuilder.Append(str);
      }
    }
    return stringBuilder.ToString();
  }

  private byte[] DecodeByteArray(string Value)
  {
    if (Value == null)
      return (byte[]) null;
    int length1 = Value.Length;
    if (length1 < 2)
      return new byte[0];
    int length2 = length1 / 2;
    byte[] numArray = new byte[length2];
    for (int index = 0; index < length2; ++index)
      numArray[index] = Convert.ToByte(Value.Substring(index * 2, 2), 16 /*0x10*/);
    return numArray;
  }

  public bool ReadValue(string SectionName, string Key, bool DefaultValue)
  {
    int result;
    return int.TryParse(this.ReadValue(SectionName, Key, DefaultValue.ToString((IFormatProvider) CultureInfo.InvariantCulture)), out result) ? result != 0 : DefaultValue;
  }

  public int ReadValue(string SectionName, string Key, int DefaultValue)
  {
    int result;
    return int.TryParse(this.ReadValue(SectionName, Key, DefaultValue.ToString((IFormatProvider) CultureInfo.InvariantCulture)), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? result : DefaultValue;
  }

  public long ReadValue(string SectionName, string Key, long DefaultValue)
  {
    long result;
    return long.TryParse(this.ReadValue(SectionName, Key, DefaultValue.ToString((IFormatProvider) CultureInfo.InvariantCulture)), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? result : DefaultValue;
  }

  public double ReadValue(string SectionName, string Key, double DefaultValue)
  {
    double result;
    return double.TryParse(this.ReadValue(SectionName, Key, DefaultValue.ToString((IFormatProvider) CultureInfo.InvariantCulture)), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? result : DefaultValue;
  }

  public byte[] ReadValue(string SectionName, string Key, byte[] DefaultValue)
  {
    string str = this.ReadValue(SectionName, Key, this.EncodeByteArray(DefaultValue));
    try
    {
      return this.DecodeByteArray(str);
    }
    catch (FormatException ex)
    {
      return DefaultValue;
    }
  }

  public DateTime ReadValue(string SectionName, string Key, DateTime DefaultValue)
  {
    DateTime result;
    return DateTime.TryParse(this.ReadValue(SectionName, Key, DefaultValue.ToString((IFormatProvider) CultureInfo.InvariantCulture)), (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AssumeLocal, out result) ? result : DefaultValue;
  }

  public void WriteValue(string SectionName, string Key, bool Value)
  {
    this.WriteValue(SectionName, Key, Value ? "1" : "0");
  }

  public void WriteValue(string SectionName, string Key, int Value)
  {
    this.WriteValue(SectionName, Key, Value.ToString((IFormatProvider) CultureInfo.InvariantCulture));
  }

  public void WriteValue(string SectionName, string Key, long Value)
  {
    this.WriteValue(SectionName, Key, Value.ToString((IFormatProvider) CultureInfo.InvariantCulture));
  }

  public void WriteValue(string SectionName, string Key, double Value)
  {
    this.WriteValue(SectionName, Key, Value.ToString((IFormatProvider) CultureInfo.InvariantCulture));
  }

  public void WriteValue(string SectionName, string Key, byte[] Value)
  {
    this.WriteValue(SectionName, Key, this.EncodeByteArray(Value));
  }

  public void WriteValue(string SectionName, string Key, DateTime Value)
  {
    this.WriteValue(SectionName, Key, Value.ToString((IFormatProvider) CultureInfo.InvariantCulture));
  }
}
