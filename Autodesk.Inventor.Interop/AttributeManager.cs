// Decompiled with JetBrains decompiler
// Type: Inventor.AttributeManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Dynamic attributes provide the ability for a programmer to add any arbitrary data to any persistent object within Autodesk Inventor.</summary>
[Guid("46D51BD4-B58D-4C94-BA7A-124B184AC687")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[DefaultMember("Type")]
[ComImport]
public interface AttributeManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns either the Autodesk Inventor document or the ApprenticeServerDocument.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns the Attribute objects that match the search criteria.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Optional input String value that specifies the name of the owning attribute set. An asterisk can be used as a wild card in the string to match partial strings. If this value is not input it will default to "*" which will match all attribute sets. The search is not case sensitive.</summary>
  /// </param>
  /// <param name="AttributeName">
  ///     <summary>Optional input String value that specifies the name of the attribute, including a compound name that contains nested sub-Attributes. An asterisk can be used as a wild card in the string to match partial strings. A dot is used as the delimiter between an attribute and its sub-attribute. If this value is not input it will default to "*" which will match all attributes. The search is not case sensitive. Thus, "Color.Green*" will match an object that has an attribute whose name is "color" with a sub-attribute, "green." The sub-attribute could also be "greenish" as well and the match would succeed. But no match is found if a 'color' object is found with no sub-attributes. On the other hand, a query with simply "Color" will match all objects which may or may not have sub-attributes, but do have the direct attribute, "color."</summary>
  /// </param>
  /// <param name="AttributeValue">
  ///     <summary>Optional input Variant value that specifies the value of the attribute. In the case of attributes that contain string values, an asterisk can be used as a wild card in the string to match partial strings. For other types, exact matches must be made. For some types, the value will be ignored, i.e. arrays. If this argument is not specified it will ignore the value and match based on the AttributeSetName and AttributeName arguments.</summary>
  /// </param>
  /// <returns />
  [DispId(50351873)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AttributesEnumerator FindAttributes(
    [MarshalAs(UnmanagedType.BStr), In] string AttributeSetName = "*",
    [MarshalAs(UnmanagedType.BStr), In] string AttributeName = "*",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AttributeValue);

  /// <summary>Method that returns attribute sets that have the specified names and values.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Optional input String value that specifies the name of the attribute set. An asterisk can be used as a wild card in the string to match partial strings. If this value is not input it will default to "*" which will match all attribute sets. The search is not case sensitive.</summary>
  /// </param>
  /// <param name="AttributeName">
  ///     <summary>Optional input String value that specifies the name of any attribute within the set, including a compound name that contains nested sub-Attributes. An asterisk can be used as a wild card in the string to match partial strings. A dot is used as the delimiter between an attribute and its sub-attribute. If this value is not input it will default to "*" which will match all attributes. The search is not case sensitive. Thus, "Color.Green*" will match an object that has an attribute whose name is "color" with a sub-attribute, "green." The sub-attribute could also be "greenish" as well and the match would succeed. But no match is found if a 'color' object is found with no sub-attributes. On the other hand, a query with simply "Color" will match all objects which may or may not have sub-attributes, but do have the direct attribute, "color."</summary>
  /// </param>
  /// <param name="AttributeValue">
  ///     <summary>Optional input Variant value that specifies the value of the attribute. In the case of attributes that contain string values, an asterisk can be used as a wild card in the string to match partial strings. For other types, exact matches must be made. For some types, the value will be ignored, i.e. arrays. If this argument is not specified it will ignore the value and match based on the AttributeSetName and AttributeName arguments.</summary>
  /// </param>
  /// <returns />
  [DispId(50351874)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AttributeSetsEnumerator FindAttributeSets(
    [MarshalAs(UnmanagedType.BStr), In] string AttributeSetName = "*",
    [MarshalAs(UnmanagedType.BStr), In] string AttributeName = "*",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AttributeValue);

  /// <summary>Method that returns the objects that have the specified attributes.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Optional input String value that specifies the name of the attribute set. An asterisk can be used as a wild card in the string to match partial strings. If this value is not input it will default to "*" which will match all attribute sets. The search is not case sensitive.</summary>
  /// </param>
  /// <param name="AttributeName">
  ///     <summary>Optional input String value that specifies the name of the attribute. An asterisk can be used as a wild card in the string to match partial strings. If this value is not input it will default to "*" which will match all attributes. The search is not case sensitive.</summary>
  /// </param>
  /// <param name="AttributeValue">
  ///     <summary>Optional input Variant value that specifies the value of the attribute. In the case of attributes that contain string values, an asterisk can be used as a wild card in the string to match partial strings. For other types, exact matches must be made. For some types, the value will be ignored, i.e. arrays. If this argument is not specified it will ignore the value and match based on the AttributeSetName and AttributeName arguments.</summary>
  /// </param>
  /// <returns />
  [DispId(50351875)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection FindObjects(
    [MarshalAs(UnmanagedType.BStr), In] string AttributeSetName = "*",
    [MarshalAs(UnmanagedType.BStr), In] string AttributeName = "*",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AttributeValue);

  /// <summary>Method that returns the objects whose AttributeSets, if converted to XML, satisfy the specified XSL pattern.</summary>
  /// <param name="XPath">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50351876)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection FindObjectsByPattern([MarshalAs(UnmanagedType.BStr), In] string XPath);

  /// <summary>Method that finds and deletes the AttributeSets of the specified names whose parent cannot be resolved. If preview flag is true, then instead of deleting these AttributeSets, it returns their collection.</summary>
  /// <param name="AttributeSetName">
  ///     <summary>Optional input String value that specifies the name of the attribute set. An asterisk can be used as a wild card in the string to match partial strings. If this value is not input it will default to "*" which will match all attribute sets. The search is not case sensitive.</summary>
  /// </param>
  /// <param name="Preview">
  ///     <summary>Optional input Boolean that specifies whether to return the collection of to preview prior to deleting them. A value of False (the default) means that the preview collection is not returned.</summary>
  /// </param>
  /// <param name="PreviewResult">
  ///     <summary>Optional output Variant that contains the collection of to preview if Preview is set to True.</summary>
  /// </param>
  /// <returns />
  [DispId(50351877)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PurgeAttributeSets([MarshalAs(UnmanagedType.BStr), In] string AttributeSetName = "*", [In] bool Preview = false, [MarshalAs(UnmanagedType.Struct), Optional] out object PreviewResult);

  /// <summary>Finds the AttributeSet of the given name for each object in the object collection. If it does not find one, it creates a new AttributeSet. returns the in the same order as the object collection. Using this method is several times faster than accessing AttributeSets for each object individually. OpenAttributeSets works correctly even if the given collection has degenerate objects such as an edge for the apex of a cone. In such a case, OpenAttributeSets succeeds for all the valid objects, and returns NULL objects for the degenerate objects.</summary>
  /// <param name="Objects">
  ///     <summary>Input ObjectCollection.</summary>
  /// </param>
  /// <param name="AttributeSetName">
  ///     <summary>Input String that specifies the name of the attribute set to find or create.</summary>
  /// </param>
  /// <returns />
  [DispId(50351881)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  AttributeSetsEnumerator OpenAttributeSets([MarshalAs(UnmanagedType.Interface), In] ObjectCollection Objects, [MarshalAs(UnmanagedType.BStr), In] string AttributeSetName);

  /// <summary>Gets the GUID that represents the last saved revision of this file. Works as a stamp of the contents of this file.</summary>
  [DispId(50351882)]
  string RevisionId { [DispId(50351882), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
