// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;

namespace Microsoft.AspNetCore.Mvc.Formatters.Xml.Extensions;

/// <summary>
/// Selects the XML serializer used to read or write XML content.
/// </summary>
public enum XmlSerializerType
{
    /// <summary>
    /// Uses <see cref="System.Xml.Serialization.XmlSerializer"/> (the default).
    /// </summary>
    XmlSerializer = 0,

    /// <summary>
    /// Uses <see cref="System.Runtime.Serialization.DataContractSerializer"/>.
    /// </summary>
    DataContractSerializer = 1
}