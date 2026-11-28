using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PA.DataAccess
{
    [Table("Specializari")]
    public class SpecializareEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nume { get; set; }

        [StringLength(300)]
        public string Descriere { get; set; }

        public decimal TarifStandard { get; set; }

        [Required, StringLength(120)]
        public string LocatieCabinet { get; set; }

        public virtual ICollection<MedicEntity> Medici { get; set; }
    }

    [Table("Medici")]
    public class MedicEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele medicului este obligatoriu."), StringLength(120)]
        public string NumeComplet { get; set; }

        [Required]
        public int SpecializareId { get; set; }

        [Required(ErrorMessage = "Email-ul este obligatoriu."), StringLength(120)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefonul este obligatoriu."), StringLength(20)]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Gradul profesional este obligatoriu."), StringLength(60)]
        public string GradProfesional { get; set; }

        public bool Activ { get; set; }

        [ForeignKey("SpecializareId")]
        public virtual SpecializareEntity Specializare { get; set; }

        public virtual ICollection<ProgramareEntity> Programari { get; set; }
    }

    [Table("Pacienti")]
    public class PacientEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string NumeComplet { get; set; }

        [Required, StringLength(13)]
        public string CNP { get; set; }

        [Required, StringLength(120)]
        public string Email { get; set; }

        [Required, StringLength(20)]
        public string Telefon { get; set; }

        public DateTime DataNasterii { get; set; }

        [Required, StringLength(80)]
        public string Oras { get; set; }

        [Required, StringLength(200)]
        public string Adresa { get; set; }

        public double Latitudine { get; set; }
        public double Longitudine { get; set; }

        public virtual ICollection<ProgramareEntity> Programari { get; set; }
    }

    [Table("Programari")]
    public class ProgramareEntity
    {
        [Key]
        public int Id { get; set; }

        public int PacientId { get; set; }
        public int MedicId { get; set; }
        public DateTime DataOra { get; set; }

        [Required, StringLength(30)]
        public string Status { get; set; }

        public decimal CostTotal { get; set; }

        [StringLength(400)]
        public string Observatii { get; set; }

        public DateTime DataCrearii { get; set; }

        [ForeignKey("PacientId")]
        public virtual PacientEntity Pacient { get; set; }

        [ForeignKey("MedicId")]
        public virtual MedicEntity Medic { get; set; }
    }

    [Table("Utilizatori")]
    public class UtilizatorEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string NumeUtilizator { get; set; }

        [Required, StringLength(100)]
        public string Parola { get; set; }

        [Required, StringLength(40)]
        public string Rol { get; set; }

        [Required, StringLength(120)]
        public string NumeComplet { get; set; }

        [Required, StringLength(120)]
        public string Email { get; set; }
    }
}
