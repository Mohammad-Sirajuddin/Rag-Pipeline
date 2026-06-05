// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionStateEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Enum indicating various transaction states.</summary>
[Guid("1AD76D24-B66B-4D76-B36A-62F86F6A4CC2")]
public enum TransactionStateEnum
{
  /// <summary>Uncommitted state.</summary>
  kUncommittedState = 36865, // 0x00009001
  /// <summary>Done/committed state.</summary>
  kDoneState = 36866, // 0x00009002
  /// <summary>Undone state.</summary>
  kUndoneState = 36867, // 0x00009003
}
