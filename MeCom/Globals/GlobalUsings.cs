// System
global using System;
global using System.Text;

// Microsoft & ASP.NET Core
global using Microsoft.AspNetCore;
global using Microsoft.EntityFrameworkCore;

// Third-Party Packages
global using FluentResults;
global using FluentValidation;

// MeCom Core & Infrastructure

global using MeCom.BackgroundServices;
global using MeCom.Database;
global using MeCom.Database.Configurations;
global using MeCom.Extensions;
global using MeCom.Helpers;
global using MeCom.Infrastructures;
global using MeCom.Globals;
global using MeCom.Models;

// Features: Products
global using MeCom.Features.Products.CreateProduct;
global using MeCom.Features.Products.DeleteProduct;
global using MeCom.Features.Products.GetProduct;
global using MeCom.Features.Products.UpdateProduct;

//HealthChecks

global using MeCom.Features.HealthChecks;

//Payments

global using MeCom.Features.Payments.CreatePayment;
global using MeCom.Features.Payments.GetPayment;
global using MeCom.Features.Payments.GetPaymentsByOrder;
global using MeCom.Features.Payments.RefundPayment;

// System
global using System.ComponentModel.DataAnnotations;
global using System.IdentityModel.Tokens.Jwt;
global using System.Net;
global using System.Security.Claims;
global using System.Threading.RateLimiting;
global using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

// Microsoft & ASP.NET Core
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.OutputCaching;
global using Microsoft.AspNetCore.Diagnostics;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.OpenApi;
global using Microsoft.Extensions.Diagnostics.HealthChecks;
global using Microsoft.AspNetCore.Diagnostics.HealthChecks;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;