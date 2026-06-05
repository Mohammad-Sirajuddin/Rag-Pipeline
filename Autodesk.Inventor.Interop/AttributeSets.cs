// Decompiled with JetBrains decompiler
// Type: Inventor.AttributeSets
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>Provides access to the objects associated with a specific object and provides the ability to create additional sets on the object. See the article in the overviews section.</summary>
[Guid("790B4EB3-7947-4D08-9510-372E93A24CF1")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AttributeSets : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the object this attribute set is attached to.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  AttributeSet this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50352129 /*0x03005001*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool get_NameIsUsed([MarshalAs(UnmanagedType.BStr), In] string AttributeSetName);

  /// <summary>Method that creates a new for the object the AttributeSets collection was obtained from. The created AttributeSet object is returned.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Input String value that specifies the name of the attribute set. The name must be unique with respect to the other attribute sets attached to this object. If it is not unique, an error will occur.</summary>
  /// </param>
  /// <param name="CopyWithOwner">
  ///     <summary>Property that specifies whether the attribute set should be copied with its owner when the object it is associated with is copied or split. If True, the attribute set is copied.</summary>
  /// </param>
  /// <returns />
  [DispId(50352130 /*0x03005002*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AttributeSet Add([MarshalAs(UnmanagedType.BStr), In] string AttributeSetName, [In] bool CopyWithOwner = false);

  /// <summary>Property that returns the object that allows you to write the contents of all of the AttributeSets attached to object as XML. The DataIO object returned supports the WriteDataToFile method with the format "XML." The AttributeSet names are used as the tag names in the XML data. Because of this, the names must be valid XML tag names. This means they must begin with a letter and can contain the following characters '_', '-', '.'. Spaces are not allowed.</summary>
  [DispId(50352132 /*0x03005004*/)]
  DataIO DataIO { [DispId(50352132 /*0x03005004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Adds a transient into this collection. This set is transient as it is available only during this session.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Input String value that specifies the name of the attribute set. The name must be unique with respect to the other attribute sets attached to this object. If it is not unique, an error will occur.</summary>
  /// </param>
  /// <param name="CopyWithOwner">
  ///     <summary>Property that specifies whether the attribute set should be copied with its owner when the object it is associated with is copied or split. If True, the attribute set is copied.</summary>
  /// </param>
  /// <returns />
  [DispId(50352133 /*0x03005005*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AttributeSet AddTransient([MarshalAs(UnmanagedType.BStr), In] string AttributeSetName, [In] bool CopyWithOwner = false);

  /// <summary>Method that returns whether the parent can be found.</summary>
  /// <param name="Parent">
  ///     <summary>Object that returns the parent. Returns Nothing if the method returns False.</summary>
  /// </param>
  /// <param name="Context">
  ///     <summary>Optional output NameValueMap object. Possible values: 	*	ParentSuppressed As Boolean. Indicates whether the parent is in a suppressed occurrence. 	*	ParentMissing As Boolean. Indicates whether the parent is in a missing (unresolved) occurrence. 	*	ParentDeleted As Boolean. Indicates whether the parent is in a deleted occurrence. 	*	KnownOccurrencePath As ComponentOccurrence. Contains the known occurrence path in which the parent lives.</summary>
  /// </param>
  /// <returns />
  [DispId(50352134 /*0x03005006*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool ParentAvailable([MarshalAs(UnmanagedType.IDispatch)] out object Parent, [MarshalAs(UnmanagedType.Struct), Optional] out object Context);
}
