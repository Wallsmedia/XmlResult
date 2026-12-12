// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace Microsoft.AspNetCore.Mvc.Formatters.Xml.Extensions
{
    /// <summary>
    /// Specifies that an action parameter or property is bound from the XML HTTP request body.
    /// Requires the XmlSerializer and/or DataContractSerializer formatters to be added to MVC,
    /// for example with <c>AddXmlFormaterExtensions()</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class FromXmlBodyAttribute : Attribute, IBinderTypeProviderMetadata
    {
        /// <inheritdoc />
        public BindingSource BindingSource => BindingSource.Body;

        /// <summary>
        /// Gets the model binder type selected by <see cref="XmlSerializerType"/> and <see cref="UseXmlBinderOnly"/>.
        /// </summary>
        /// <remarks>
        /// Requires the XmlSerializer and/or DataContractSerializer formatters to be added to MVC.
        /// </remarks>
        public Type BinderType => UseXmlBinderOnly ?
                                    (XmlSerializerType == XmlSerializerType.DataContractSerializer ? typeof(DcXmlBodyModelBinderOnly) : typeof(XmlBodyModelBinderOnly)) :
                                    (XmlSerializerType == XmlSerializerType.DataContractSerializer ? typeof(DcXmlBodyModelBinder) : typeof(XmlBodyModelBinder));

        /// <summary>
        /// Gets or sets the serializer used to read the request body.
        /// Defaults to <see cref="Extensions.XmlSerializerType.XmlSerializer"/>.
        /// </summary>
        public XmlSerializerType XmlSerializerType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether only the input formatter selected by <see cref="XmlSerializerType"/>
        /// is used. When <see langword="false"/>, that formatter is tried first and the other configured
        /// input formatters remain available as fallbacks.
        /// </summary>
        public bool UseXmlBinderOnly { get; set; }

    }
}
