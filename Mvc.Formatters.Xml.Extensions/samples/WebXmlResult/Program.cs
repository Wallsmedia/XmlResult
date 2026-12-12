// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

var builder = WebApplication.CreateBuilder(args);

// "AddXmlFormaterExtensions()" initialize the Asp .Net Core MVC to use of XmlResult and FromXmlBody:
//  - It adds the XmlSerializer and DataContractSerializer formatters to MVC.
//  - It adds the XmlResult and FromXmlBody Extension to MVC.
builder.Services.AddControllers().AddXmlFormaterExtensions();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();