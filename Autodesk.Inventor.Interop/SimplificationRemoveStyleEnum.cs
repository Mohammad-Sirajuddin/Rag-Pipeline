// Decompiled with JetBrains decompiler
// Type: Inventor.SimplificationRemoveStyleEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Constants identifying how embosses/holes/chamfers/fillets/pockets/tunnels are removed.</summary>
[Guid("50AF6BE6-CAA1-4795-8CD9-8811D106E553")]
public enum SimplificationRemoveStyleEnum
{
  /// <summary>Do not remove any.</summary>
  kSimplificationRemoveNone = 118785, // 0x0001D001
  /// <summary>Remove all.</summary>
  kSimplificationRemoveAll = 118786, // 0x0001D002
  /// <summary>Remove in range.</summary>
  kSimplificationRemoveByRange = 118787, // 0x0001D003
}
