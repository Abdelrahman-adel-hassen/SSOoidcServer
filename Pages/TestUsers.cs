// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.

using IdentityModel;
using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityServer;
using Duende.IdentityServer.Test;

namespace DummyOidcServer;

public static class TestUsers
{
    public static List<TestUser> Users = new List<TestUser>
    {
        new TestUser
        {
            SubjectId = "1000004646",  // Matches your Angular code's mock Owner ID
            Username = "testuserCenter",
            Password = "Pass123$",
            Claims =
            {
                new Claim(JwtClaimTypes.Name, "Test User"),
                new Claim(JwtClaimTypes.GivenName, "Test"),
                new Claim(JwtClaimTypes.FamilyName, "User"),
                new Claim(JwtClaimTypes.Email, "test@example.com"),
                // Add custom claims if needed, e.g., for your /usermanagment/user endpoint
                new Claim("idNumber", "1000004646")  // Ties into your Angular auth logic
            }
        },
        new TestUser
        {
            SubjectId = "2123412423",  // Matches your Angular code's mock Owner ID
            Username = "testuserCounselor",
            Password = "Pass123$",
            Claims =
            {
                new Claim(JwtClaimTypes.Name, "Test User"),
                new Claim(JwtClaimTypes.GivenName, "Test"),
                new Claim(JwtClaimTypes.FamilyName, "User"),
                new Claim(JwtClaimTypes.Email, "test@example.com"),
                // Add custom claims if needed, e.g., for your /usermanagment/user endpoint
                new Claim("idNumber", "2123412423")  // Ties into your Angular auth logic
            }
        },
        new TestUser
        {
            SubjectId = "1054495781",  // Matches your Angular code's mock Owner ID
            Username = "testuserCustomer",
            Password = "Pass123$",
            Claims =
            {
                new Claim(JwtClaimTypes.Name, "Test User"),
                new Claim(JwtClaimTypes.GivenName, "Test"),
                new Claim(JwtClaimTypes.FamilyName, "User"),
                new Claim(JwtClaimTypes.Email, "test@example.com"),
                // Add custom claims if needed, e.g., for your /usermanagment/user endpoint
                new Claim("idNumber", "1054495781")  // Ties into your Angular auth logic
            }
        },
        new TestUser
        {
            SubjectId = "b.aljadoa",  // Matches your Angular code's mock Owner ID
            Username = "testuserAdmin",
            Password = "Pass123$",
            Claims =
            {
                new Claim(JwtClaimTypes.Name, "Test User"),
                new Claim(JwtClaimTypes.GivenName, "Test"),
                new Claim(JwtClaimTypes.FamilyName, "User"),
                new Claim(JwtClaimTypes.Email, "test@example.com"),
                // Add custom claims if needed, e.g., for your /usermanagment/user endpoint
                new Claim("idNumber", "b.aljadoa")  // Ties into your Angular auth logic
            }
        }
    };
}