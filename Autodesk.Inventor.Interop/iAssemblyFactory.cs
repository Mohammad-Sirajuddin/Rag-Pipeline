// Decompiled with JetBrains decompiler
// Type: Inventor.iAssemblyFactory
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The iAssemblyFactory object provides access to the iAssembly table and provides methods to create iAssembly members.</summary>
[Guid("B76D6529-D84D-4A66-8215-58B6A32D56A9")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface iAssemblyFactory
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent AssemblyComponentDefinition of the factory.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  AssemblyComponentDefinition Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that converts the iAssembly factory to a regular assembly. When an iAssembly factory is converted to a regular assembly, all of the iAssembly members created from the factory become sick.</summary>
  /// <returns />
  [DispId(100680961)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Read-write property that gets and sets the default row for this iAssemblyFactory.</summary>
  [DispId(100680963)]
  iAssemblyTableRow DefaultRow { [DispId(100680963), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100680963), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that returns the iAssemblyTableColumns collection object.</summary>
  [DispId(100680964)]
  iAssemblyTableColumns TableColumns { [DispId(100680964), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the iAssemblyTableRows collection object.</summary>
  [DispId(100680965)]
  iAssemblyTableRows TableRows { [DispId(100680965), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the excel spreadsheet that represents the iAssembly table.</summary>
  [DispId(100680966)]
  object ExcelWorkSheet { [DispId(100680966), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the directory location for the newly created iAssembly members.</summary>
  [DispId(100680967)]
  string MemberCacheDir { [DispId(100680967), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-write property that gets and sets whether the edits to a member should affect just the active member or all members within the factory.</summary>
  [DispId(100680968)]
  MemberEditScopeEnum MemberEditScope { [DispId(100680968), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100680968), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that creates an iAssembly member using the parameter values in a row. The created iAssemblyMember is returned. If the member already exists, the member is updated and the iAssemblyMember object is returned.</summary>
  /// <param name="Row">
  ///     <summary>Optional input Variant that specifies the row number within an iAssembly table. The row index is specified either by a Long (row index), a String (MemberName), or an iAssemblyTableRow object. If the argument is not specified, the default row of the factory will be used to create the iAssembly member.</summary>
  /// </param>
  /// <returns />
  [DispId(100680969)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CreateMember([MarshalAs(UnmanagedType.Struct), In, Optional] object Row);

  /// <summary>Property that gets the options for the factory.</summary>
  [DispId(100680970)]
  FactoryOptions FactoryOptions { [DispId(100680970), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the column to use as the file name column.</summary>
  [DispId(100680971)]
  iAssemblyTableColumn FileNameColumn { [DispId(100680971), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(100680971), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that exports the iAssemblyFactory to an external file.</summary>
  /// <param name="FileName">
  ///     <summary>Input string that specifies the file name to export the iAssemblyFactory to.</summary>
  /// </param>
  /// <param name="FileFormat">
  ///     <summary>Input FileFormatEnum that specifies the file format to save to.</summary>
  /// </param>
  /// <param name="Options">
  ///     <summary>Optional input NameValueMap object that specifies additional options for export.</summary>
  /// </param>
  /// <returns />
  [DispId(100680972)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Export([MarshalAs(UnmanagedType.BStr), In] string FileName, [In] FileFormatEnum FileFormat, [MarshalAs(UnmanagedType.Struct), In, Optional] object Options);
}
