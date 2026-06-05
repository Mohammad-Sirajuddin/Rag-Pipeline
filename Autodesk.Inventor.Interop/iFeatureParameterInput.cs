// Decompiled with JetBrains decompiler
// Type: Inventor.iFeatureParameterInput
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The iFeatureParameterInput object contains the information associated with a parameter of an iFeature.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("95B2DD02-374C-41C5-998C-7FCF8BDCA452")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface iFeatureParameterInput
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that gets the prompt that is used for this input during the placement of the iFeature.</summary>
  [DispId(83943681)]
  string Prompt { [DispId(83943681), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets the name associated with this input. When placing an iFeature using the API you can use the name to identify each input when assigning the desired values and entities.</summary>
  [DispId(83943684)]
  string Name { [DispId(83943684), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the type of geometry that are valid. The value returned is the sum of values specifying the valid entity types.</summary>
  [DispId(83943683)]
  iFeatureEntityInputTypeEnum EntityType { [DispId(83943683), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parameter in the model this iFeature parameter is dependent on. This property will return Nothing in the case where the iFeatureDefinition object is not associated with an iFeature instance.</summary>
  [DispId(83943937)]
  Parameter Parameter { [DispId(83943937), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets the expression which specifies the default value and unit. This is the default value of the Expression property. This property will fail in the case where the iFeatureDefinition object is associated with an iFeature instance.</summary>
  [DispId(83943938)]
  string DefaultExpression { [DispId(83943938), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets and sets the expression of the parameter.</summary>
  [DispId(83943939)]
  string Expression { [DispId(83943939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(83943939), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property specifies if this parameter input is used to define the custom depth of a punch tool.</summary>
  [DispId(83943945)]
  bool IsPunchToolDepth { [DispId(83943945), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of limit values if the LimitType is kParamLimitList. This property will fail in the case where the iFeatureDefinition object is associated with an iFeature instance.</summary>
  [DispId(83943940)]
  int LimitListCount { [DispId(83943940), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets the expressions of the LimitType kParamLimitList. This property will fail in the case where the iFeatureDefinition object is associated with an iFeature instance.</summary>
  /// <param name="Index">
  ///     <summary>Input Long value that specifies the index of the expression to return.</summary>
  /// </param>
  /// <returns />
  [DispId(83943941)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string LimitListExpressions([In] int Index);

  /// <summary>Method that gets the expressions of the LimitType kParamLimitRange. If the LeftLimitValue and LeftRangeSpec strings are NULL, there is no lower limit for the values that the user can enter. Similarly if the RightLimitValue and RightRangeSpec strings are NULL, there is no upper limit for the values that the user can enter. This property will fail in the case where the iFeatureDefinition object is associated with an iFeature instance.</summary>
  /// <param name="LeftLimitValue">
  ///     <summary>Output String that contains the expression of the lower limit value. If an empty string is returned then there is no lower limit.</summary>
  /// </param>
  /// <param name="LeftRangeSpec">
  ///     <summary>Output String that contains the comparison operator used for the lower range. If an empty string is returned then there is no lower limit.</summary>
  /// </param>
  /// <param name="RightRangeSpec">
  ///     <summary>Output String that contains the expression of the upper limit value. If an empty string is returned then there is no upper limit.</summary>
  /// </param>
  /// <param name="RightLimitValue">
  ///     <summary>Output String that contains the comparison operator used for the upper range. If an empty string is returned then there is no upper limit.</summary>
  /// </param>
  /// <returns />
  [DispId(83943942)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void LimitRangeExpressions(
    [MarshalAs(UnmanagedType.BStr)] out string LeftLimitValue,
    [MarshalAs(UnmanagedType.BStr)] out string LeftRangeSpec,
    [MarshalAs(UnmanagedType.BStr)] out string RightRangeSpec,
    [MarshalAs(UnmanagedType.BStr)] out string RightLimitValue);

  /// <summary>Property that returns the limit type of the parameter. If this returns kParamLimitRange, the LimitExpression property will return the upper and lower limits will be two limit values: the value of the lower and upper bounds. If the LimitType property is kParamLimitList there will be n values. This property will fail in the case where the iFeatureDefinition object is associated with an iFeature instance.</summary>
  [DispId(83943943)]
  iFeatureParamLimitTypeEnum LimitType { [DispId(83943943), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/(Sets) the evaluation of this iFeature parameter in database units. Setting this is equivalent to setting the 'Expression' with the constant string.</summary>
  [DispId(83943944)]
  double Value { [DispId(83943944), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83943944), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
