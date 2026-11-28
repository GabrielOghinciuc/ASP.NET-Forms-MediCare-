using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using PA.Models;

namespace PA.BusinessLogic
{
    /// <summary>
    /// Serviciu pentru serializare si deserializare XML si Binara,
    /// cu tratarea completa a exceptiilor (try-catch-throw-finally).
    /// </summary>
    public class SerializareService
    {
        public void SerializeazaXml<T>(T obiect, string caleFisier)
        {
            FileStream fs = null;
            try
            {
                if (obiect == null)
                    throw new AplicatieException("Nu se poate serializa XML un obiect nul.", "SerializareService.SerializeazaXml");

                string dir = Path.GetDirectoryName(caleFisier);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var serializer = new XmlSerializer(typeof(T));
                fs = new FileStream(caleFisier, FileMode.Create, FileAccess.Write);
                serializer.Serialize(fs, obiect);
            }
            catch (AplicatieException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare la serializarea XML: " + ex.Message, "SerializareService.SerializeazaXml", ex);
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }
            }
        }

        public T DeserializeazaXml<T>(string caleFisier)
        {
            FileStream fs = null;
            try
            {
                if (!File.Exists(caleFisier))
                    throw new AplicatieException("Fisierul XML nu exista: " + Path.GetFileName(caleFisier), "SerializareService.DeserializeazaXml");

                var serializer = new XmlSerializer(typeof(T));
                fs = new FileStream(caleFisier, FileMode.Open, FileAccess.Read);
                return (T)serializer.Deserialize(fs);
            }
            catch (AplicatieException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare la deserializarea XML: " + ex.Message, "SerializareService.DeserializeazaXml", ex);
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }
            }
        }

        public void SerializeazaBinar<T>(T obiect, string caleFisier)
        {
            FileStream fs = null;
            try
            {
                if (obiect == null)
                    throw new AplicatieException("Nu se poate serializa binar un obiect nul.", "SerializareService.SerializeazaBinar");

                string dir = Path.GetDirectoryName(caleFisier);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var formatter = new BinaryFormatter();
                fs = new FileStream(caleFisier, FileMode.Create, FileAccess.Write);
                formatter.Serialize(fs, obiect);
            }
            catch (AplicatieException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare la serializarea binara: " + ex.Message, "SerializareService.SerializeazaBinar", ex);
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }
            }
        }

        public T DeserializeazaBinar<T>(string caleFisier)
        {
            FileStream fs = null;
            try
            {
                if (!File.Exists(caleFisier))
                    throw new AplicatieException("Fisierul binar nu exista: " + Path.GetFileName(caleFisier), "SerializareService.DeserializeazaBinar");

                var formatter = new BinaryFormatter();
                fs = new FileStream(caleFisier, FileMode.Open, FileAccess.Read);
                return (T)formatter.Deserialize(fs);
            }
            catch (AplicatieException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new AplicatieException("Eroare la deserializarea binara: " + ex.Message, "SerializareService.DeserializeazaBinar", ex);
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                    fs.Dispose();
                }
            }
        }
    }
}
