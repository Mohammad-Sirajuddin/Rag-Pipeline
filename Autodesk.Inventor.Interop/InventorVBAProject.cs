// Decompiled with JetBrains decompiler
// Type: Inventor.InventorVBAProject
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Represents Autodesk Inventor's VBA project.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("95C6C576-FC7A-4B16-B565-BFABEF69B013")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface InventorVBAProject
{
  /// <summary>Gets/Sets the projects display name.</summary>
  [DispId(50368769)]
  string Name { [DispId(50368769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50368769), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that saves the project to a specified location. Please note that this method works only for user-defined VBA projects. It will not work with Application or Document VBA projects, which are built in.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input String that specifies the full path of the project file to save.</summary>
  /// </param>
  /// <returns />
  [DispId(50368770)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveAs([MarshalAs(UnmanagedType.BStr), In] string FullFileName);

  /// <summary>Method that saves the VBA project.</summary>
  /// <returns />
  [DispId(50368771)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Save();

  /// <summary>Property that indicates if this project has been saved or not.</summary>
  [DispId(50368772)]
  bool Saved { [DispId(50368772), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that closes this project. Please note that this method works only for user-defined VBA projects. It will not work with Application or Document VBA projects, which are built in.</summary>
  /// <returns />
  [DispId(50368773)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Close();

  /// <summary>Property that returns a constant specifying the type of VBA project this project is.</summary>
  [DispId(50368774)]
  VBAProjectTypeEnum ProjectType { [DispId(50368774), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the VBA project that corresponds to this InventorVBAProject.</summary>
  [DispId(50368775)]
  object VBProject { [DispId(50368775), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the InventorVBAComponents contained in this project.</summary>
  [DispId(50368776)]
  InventorVBAComponents InventorVBAComponents { [DispId(50368776), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
