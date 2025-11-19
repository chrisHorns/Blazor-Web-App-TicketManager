using System;
using System.ComponentModel.DataAnnotations;

namespace Blazor_Web_App_Tutorial_new.Models
{
	public enum AnfrageStatus
	{
		Offen = 0,
		InBearbeitung = 1,
		Geschlossen = 2
	}

	public class Anfrage
	{
		public int Id { get; set; }

		[Required, StringLength(100)]
		public string Name { get; set; } = string.Empty;

		[Required, StringLength(200)]
		public string Adresse { get; set; } = string.Empty;

		[Required, StringLength(50)]
		public string Telefonnummer { get; set; } = string.Empty;

		[Required, EmailAddress, StringLength(200)]
		public string Email { get; set; } = string.Empty;

		[Required, StringLength(2000)]
		public string Text { get; set; } = string.Empty;

		public DateTime Erstellungsdatum { get; set; } = DateTime.UtcNow;
	}
}
