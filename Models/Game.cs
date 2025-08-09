using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GamesShopMVC.Models;

public partial class Game
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    public string Descripton { get; set; } = null!;

    public string? ImgUrl { get; set; }

    public int Price { get; set; }
}
