using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Servicios
{
    /// <summary>
    /// Convierte contraseñas en hashes (PBKDF2) y las verifica. Nunca se guarda el texto original.
    /// </summary>
    public class ServicioContrasena
    {
        private const int Iteraciones = 100000;   // cuántas veces se repite el cálculo (más = más seguro)
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        // Resultado: "iteraciones.sal.hash". La sal es distinta en cada contraseña.
        public string Hash(string contrasena)
        {
            byte[] sal = new byte[TamanoSal];
            using (var generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal);

            using var derivador = new Rfc2898DeriveBytes(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256);
            byte[] hash = derivador.GetBytes(TamanoHash);

            return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
        }

        public bool Verificar(string contrasena, string almacenado)
        {
            if (string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(almacenado))
                return false;

            string[] partes = almacenado.Split('.');
            if (partes.Length != 3 || !int.TryParse(partes[0], out int iteraciones))
                return false;

            try
            {
                byte[] sal = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);

                using var derivador = new Rfc2898DeriveBytes(contrasena, sal, iteraciones, HashAlgorithmName.SHA256);
                byte[] calculado = derivador.GetBytes(esperado.Length);

                // Comparación de tiempo constante: no revela cuántos bytes coincidían.
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;   // el valor guardado está dañado
            }
        }
    }
}
