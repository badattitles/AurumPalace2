using System;
using Newtonsoft.Json;

namespace AurumPalace.Models
{
    /// <summary>
    /// Nodo "usuario": las personas que entran a la app. Las propiedades se llaman igual que los campos
    /// del documento para que la correspondencia con Firebase sea uno a uno.
    /// El registro se guarda bajo el uid de Firebase Auth (usuario/&lt;uid&gt;), asi las reglas de seguridad
    /// pueden saber si quien escribe es administrador (decision D21).
    /// </summary>
    public class Usuario : IEntidadFirebase
    {
        /// <summary>
        /// Texto fijo que se guarda en "clave": la contrasena real la gestiona Firebase Auth y nunca se guarda.
        /// </summary>
        public const string MarcadorClave = "gestionada por Firebase Auth";

        public long idusuario { get; set; }
        public string usuario { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string correo { get; set; }
        public string clave { get; set; } = MarcadorClave;
        public bool is_active { get; set; } = true;
        public bool is_admin { get; set; } = false;
        public DateTime fechacreacion { get; set; }

        /// <summary>uid de Firebase Auth. Es la clave del registro, no un campo del nodo.</summary>
        [JsonIgnore]
        public string IdFirebase { get; set; }

        [JsonIgnore]
        public string ClaveFirebase => IdFirebase;

        /// <summary>Nombres y apellidos juntos, para mostrar en pantalla.</summary>
        [JsonIgnore]
        public string NombreCompleto => $"{nombres} {apellidos}".Trim();
    }
}
