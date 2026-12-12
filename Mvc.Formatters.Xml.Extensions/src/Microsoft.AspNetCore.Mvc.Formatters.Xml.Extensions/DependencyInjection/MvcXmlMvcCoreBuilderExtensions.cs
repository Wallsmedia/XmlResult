// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;
using Microsoft.AspNetCore.Mvc.Formatters.Xml.Internal;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for adding the XML formatter extensions to <see cref="IMvcCoreBuilder"/>.
/// </summary>
public static class MvcXmlMvcCoreBuilderExtensions
{
    /// <summary>
    /// Adds the XmlSerializer and DataContractSerializer formatters to MVC and registers the
    /// services required by <c>XmlResult</c> and <c>FromXmlBodyAttribute</c>.
    /// </summary>
    /// <param name="builder">The <see cref="IMvcCoreBuilder"/>.</param>
    /// <returns>The <see cref="IMvcCoreBuilder"/>.</returns>
    public static IMvcCoreBuilder AddXmlFormaterExtensions(this IMvcCoreBuilder builder)
    {
        if (builder == null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        builder.AddXmlDataContractSerializerFormatters();
        builder.AddXmlSerializerFormatters();
        AddXmlFormaterExtensionsServices(builder.Services);

        return builder;
    }

    // Internal for testing.
    internal static void AddXmlFormaterExtensionsServices(IServiceCollection services)
    {
        services.TryAddSingleton<XmlDcResultExecutor>();
        services.TryAddTransient<DcXmlBodyModelBinder>();
        services.TryAddTransient<DcXmlBodyModelBinderOnly>();

        services.TryAddSingleton<XmlResultExecutor>();
        services.TryAddTransient<XmlBodyModelBinder>();
        services.TryAddTransient<XmlBodyModelBinderOnly>();
    }
}
