using System;
using System.ComponentModel.DataAnnotations;

namespace LambdaNetAspire.Web.Model;

public class User
{
    [Required]
    [StringLength(16, MinimumLength = 5)]
    public string Username { get; set; }
}
