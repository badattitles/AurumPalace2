using Newtonsoft.Json;

namespace AurumPalace.Services
{
    /// <summary>
    /// Lo que devuelve Firebase Auth al iniciar sesion, registrarse o renovar el token.
    /// Login y registro usan nombres camelCase; la renovacion usa snake_case: se aceptan ambos.
    /// </summary>
    public class RespuestaAuth
    {
        /// <summary>uid del usuario en Firebase Auth.</summary>
        [JsonProperty("localId")]
        public string Uid { get; set; }

        [JsonProperty("user_id")]
        private string UidRenovacion { set => Uid = value; }

        [JsonProperty("email")]
        public string Correo { get; set; }

        /// <summary>Token que se envia en cada consulta a la base (dura 1 hora).</summary>
        [JsonProperty("idToken")]
        public string IdToken { get; set; }

        [JsonProperty("id_token")]
        private string IdTokenRenovacion { set => IdToken = value; }

        /// <summary>Token de larga duracion que sirve para pedir un IdToken nuevo.</summary>
        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }

        [JsonProperty("refresh_token")]
        private string RefreshTokenRenovacion { set => RefreshToken = value; }

        /// <summary>Segundos de vida del IdToken.</summary>
        [JsonProperty("expiresIn")]
        public int SegundosDeVida { get; set; }

        [JsonProperty("expires_in")]
        private int SegundosDeVidaRenovacion { set => SegundosDeVida = value; }
    }
}
