// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using System;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.AspNetCore.Mvc.Formatters.Xml.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Microsoft.AspNetCore.Mvc.Formatters.Xml.Extensions;

/// <summary>
/// An action result which formats the given object as XML using the serializer selected by
/// <see cref="XmlSerializerType"/>.
/// </summary>
public class XmlResult : ActionResult {
    /// <summary>
    /// Creates a new <see cref="XmlResult"/> with the given <paramref name="value"/>.
    /// Requires the XmlSerializer and/or DataContractSerializer formatters to be added to MVC.
    /// </summary>
    /// <param name="value">The value to format as XML.</param>
    public XmlResult(object value) {
        Value = value;
    }

    /// <summary>
    /// Creates a new <see cref="XmlResult"/> with the given <paramref name="value"/>.
    /// Requires the XmlSerializer and/or DataContractSerializer formatters to be added to MVC.
    /// </summary>
    /// <param name="value">The value to format as XML.</param>
    /// <param name="serializerSettings">The <see cref="XmlWriterSettings"/> to be used by
    /// the formatter.</param>
    /// <exception cref="ArgumentNullException"><paramref name="serializerSettings"/> is <see langword="null"/>.</exception>
    public XmlResult(object value, XmlWriterSettings serializerSettings) {
        Value = value;
        XmlSerializerSettings = serializerSettings ?? throw new ArgumentNullException(nameof(serializerSettings));
    }

    /// <summary>
    /// Gets or sets the XML serializer used to format <see cref="Value"/>.
    /// Defaults to <see cref="Extensions.XmlSerializerType.XmlSerializer"/>.
    /// </summary>
    public XmlSerializerType XmlSerializerType { get; set; }

    /// <summary>
    /// Gets or sets the Content-Type header value of the response.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="XmlWriterSettings"/> used when writing the XML response.
    /// </summary>
    public XmlWriterSettings? XmlSerializerSettings { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code of the response. When <see langword="null"/>, the status code is left unchanged.
    /// </summary>
    public int? StatusCode { get; set; }

    /// <summary>
    /// Gets or sets the value to be formatted.
    /// </summary>
    public object? Value { get; set; }

    /// <inheritdoc />
    public override Task ExecuteResultAsync(ActionContext context) {
        if (context == null) {
            throw new ArgumentNullException(nameof(context));
        }
        var services = context.HttpContext.RequestServices;
        IXmlResultExecutor? executor = null;
        string serviceName = string.Empty;

        switch (XmlSerializerType) {
            case XmlSerializerType.XmlSerializer:
                executor = services.GetService<XmlResultExecutor>();
                serviceName = "XmlSerializerFormatterServices";
                break;
            case XmlSerializerType.DataContractSerializer:
                executor = services.GetService<XmlDcResultExecutor>();
                serviceName = "XmlDataContractSerializerFormatterServices";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(XmlSerializerType));
        }
        if (executor == null) {
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger<XmlResult>();
            // The executor was not registered, so the XML formatters were not added to MVC.
            logger.NoExecutor(XmlSerializerType.ToString());
            context.HttpContext.Response.StatusCode = StatusCodes.Status406NotAcceptable;
#if DEBUG
            var msg = Resources.XmlFromater_WasNotSetup_To_Mvc(serviceName);
            context.HttpContext.Response.ContentType = "text/html";
            MvcXmlLoggerExtensions.StringToHttpContext(context.HttpContext, msg);
#endif
            return Task.FromResult(0);
        }

        return executor.ExecuteAsync(context, this);
    }

}
