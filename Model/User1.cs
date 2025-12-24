using System;
using System.Collections.Generic;

namespace Ngulik.Model;

/// <summary>
/// user data
/// </summary>
public partial class User1
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Email { get; set; }
    public string? Password { get; set; }
}
