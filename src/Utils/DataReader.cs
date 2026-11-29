using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Cyvatar.src.Utils
{
    /// <summary>
    /// Classe que permite ler um ficheiro de configuração em formato json e obter os campos deste ficheiro convertidos para o tipo desejado.
    /// </summary>
    public class DataReader
    {
        #region Constantes

        private const string _encryptionKey = "_YoUrMoThEr_.25";
        private const string _encryptionPrefix = "___enc___";
        private static readonly byte[] _initializationVector = new byte[16];

        private const string _defaultConfigurationFolderName = "Configurations";

        #endregion Constantes

        #region Propriedades

        /// <summary>
        /// Nome do Ficheiro onde vão ser lidas as configurações (sem extensão).
        /// </summary>
        private string ConfigurationsFileName { get; set; }

        /// <summary>
        /// Diretório onde se encontra o ficheiro de configuração. Por defeito, é uma pasta com o nome definido em <see cref="_defaultConfigurationFolderName"/>.
        /// </summary>
        private string ConfigurationsFolderPath
        {
            get => _configurationFolderPath;

            set
            {
                var relativeFolderPath = value;
                if (string.IsNullOrEmpty(value))
                    relativeFolderPath = _defaultConfigurationFolderName;

                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativeFolderPath);

                if (!Directory.Exists(folderPath))
                    throw new DirectoryNotFoundException($"O diretório '{value}' (onde se encontraria o ficheiro de configuração) não existe.");

                _configurationFolderPath = folderPath;
            }
        }
        private string _configurationFolderPath;

        /// <summary>
        /// Percurso completo até o ficheiro com as configurações.
        /// </summary>
        private string ConfigurationsFilePath
        {
            get
            {
                if (string.IsNullOrEmpty(_configurationFilePath))
                    _configurationFilePath = Path.Combine(ConfigurationsFolderPath, $"{ConfigurationsFileName}.json");

                if (!File.Exists(_configurationFilePath))
                    throw new FileNotFoundException($"O ficheiro de configuração '{ConfigurationsFileName}.json' não existe no diretório '{ConfigurationsFolderPath}'.");

                return _configurationFilePath;
            }
        }
        private string _configurationFilePath;

        /// <summary>
        /// Lista com os nomes dos campos que devem estar encriptados.
        /// </summary>
        private List<string> EncryptedFields { get; set; }

        /// <summary>
        /// Número de campos que se espera obter a partir do ficheiro de configuração.
        /// </summary>
        private int ExpectedFieldsCount { get; set; } = 0;

        /// <summary>
        /// Conjunto de configurações obtidas a partir da conversão de um json para um Dicionário.
        /// </summary>
        private Dictionary<string, object> Configurations
        {
            get => _configurations;
            set
            {
                _configurations = value;

                // Validar que todas as configurações foram extraidas com sucesso. Verifica-se isso apenas se o número de campos esperado for especificado (é diferente de zero) 
                if (ExpectedFieldsCount != 0 && _configurations.Count != ExpectedFieldsCount)
                    throw new Exception($@"WrongFieldCount: O ficheiro de configurações *{ConfigurationsFilePath}* tem {_configurations.Count} campos, mas o número de campos esperado é {ExpectedFieldsCount}. Verifique que: 
        1- O ficheiro de configurações esteja no formato correto de acordo com a última versão do Serviço;{Environment.NewLine}");

                // caso não existirem campos a serem encriptados assume-se que estas configurações estejam já na forma correta
                if (EncryptedFields == null) return;

                // no caso existirem campos que devem estar encriptados, então verifica-se que estejam de fato assim
                EnsureFieldsEncription();
            }
        }
        private Dictionary<string, object> _configurations;

        #endregion Propriedades

        #region Construtores

        /// <summary>
        /// Cria a instância de um leitor de configurações. Este leitor permite obter o valor dos campos contidos na configuração no tipo desejado (string, int, bool, List, ...)
        /// </summary>
        /// <param name="configFileName">Nome do ficheiro json onde se encontram as configurações.</param>
        /// <param name="encryptedFields">Lista com os nomes dos campos que devem ser encriptados no ficheiro de configuração. Se a lista for vazia (Default), nenhum campo é encriptado.</param>
        /// <param name="expectedFieldsCount">Permite validar de acordo com o número de campos que espera-se encontrar no ficheiro. Se o número for 0 (Default), não é feita esta validação.</param>
        /// <param name="configurationsFolderPath">Percurso até o diretório onde se encontra o ficheiro de configuração. Se não for identificado (Default) o ficheiro será procurado na pasta "Configurations", que se encontra no Diretório raiz do Programa.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="DirectoryNotFoundException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public DataReader(string configFileName, List<string> encryptedFields = null, int expectedFieldsCount = 0, string configurationsFolderPath = "")
        {
            // O nome do ficheiro de configurações não pode ser vazio.
            if (string.IsNullOrWhiteSpace(configFileName)) throw new ArgumentNullException(nameof(configFileName));

            ConfigurationsFileName = configFileName;
            EncryptedFields = encryptedFields;
            ExpectedFieldsCount = expectedFieldsCount;
            ConfigurationsFolderPath = configurationsFolderPath;

            string json = File.ReadAllText(ConfigurationsFilePath);
            Configurations = JsonConvert.DeserializeObject<Dictionary<string, object>>(json); // obter as configurações no ficheiro json
        }

        #endregion Construtores

        #region Métodos

        /// <summary>
        /// Garante que os campos definidos como encriptados sejam desencriptados para uso interno, e encriptados no ficheiro.
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void EnsureFieldsEncription()
        {
            bool updateConfigFile = false;  // diz se é necessário atualizar o ficheiro de configurações
            var updatedConfigurations = new Dictionary<string, object>(Configurations); // as configurações a serem retornadas
            foreach (var field in EncryptedFields)
            {
                // evita ter campos a faltar nas configurações
                if (!Configurations.ContainsKey(field))
                    throw new KeyNotFoundException($"Campo {field} não encontrado no ficheiro de configurações {ConfigurationsFilePath}.");

                // O caso esperado é ter este campo encriptado
                if (Configurations[field].ToString().StartsWith(_encryptionPrefix))
                {
                    // a string tem um prefixo ao ser encriptada, este é removido antes do seu uso
                    var encryptedContent = Configurations[field].ToString().Substring(_encryptionPrefix.Length);
                    Configurations[field] = DecryptField(encryptedContent); // os dados retornados não devem estar encriptados então atualiza-se este valor
                }
                // Caso um dos campos do ficheiro, que deveriam estar encriptados, estiver desincriptado:
                else
                {
                    updateConfigFile = true;  // o ficheiro de configurações deve ser atualizado
                    updatedConfigurations[field] = EncryptField(Configurations[field].ToString());  // encripta-se este campo
                }
            }

            // Atualizar o ficheiro de configurações
            if (updateConfigFile) UpdateConfigurationFile(updatedConfigurations);
        }

        /// <summary>
        /// Atualiza o conteúdo de um determinado ficheiro de configurações.
        /// </summary>
        /// <param name="newConfigurationsFileData">os dados atualizados, sobre as configurações, que devem ser colocados no ficheiro</param>
        public void UpdateConfigurationFile(Dictionary<string, object> newConfigurationsFileData)
        {
            try
            {
                // Converter o dicionáiro para uma string JSON
                string jsonContent = JsonConvert.SerializeObject(newConfigurationsFileData, Formatting.Indented);
                // Escrever a string no ficheiro
                File.WriteAllText(ConfigurationsFilePath, jsonContent);

                Console.WriteLine($"Configurações gravadas com sucesso em {ConfigurationsFilePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ao tentar gravar configurações no ficheiro {ConfigurationsFilePath} surgiu o seguinte erro: {ex.Message}");
            }
        }

        /// <summary>
        /// Retorna o valor de um Campo das configurações convertido para o tipo especificado.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="configurations">Conjunto de configurações obtidas a partir da conversão de um json para um Dicionário</param>
        /// <param name="fieldName">O nome do campo cujo valor se deseja converter para uma lista. Deve corresponder ao parâmetro do objeto json</param>
        /// <returns>Instancia do tipo desejado</returns>
        /// <exception cref="KeyNotFoundException">O campo não existe nas configurações.</exception>
        /// <exception cref="InvalidCastException">Impossível converter o conteúdo do campo para um determinado tipo.</exception>
        public T GetFieldValue<T>(string fieldName)
        {
            // Primeiro garante-se que o campo existe
            if (!Configurations.TryGetValue(fieldName, out object value))
                throw new KeyNotFoundException($"O campo '{fieldName}' não existe nas configurações.");

            // retorna-se o valor convertido para o tipo especificado
            return ConvertValueToType<T>(value);
        }

        /// <summary>
        /// Algumas das configurações consistem numa lista de elementos (geralmente separados por espaço) mas dentro de uma unica string.
        /// Por exemplo: "Campo": "item1 item2 item3". Este método converte esta string na lista de valores que ela contém.
        /// </summary>
        /// <param name="configurations">Conjunto de configurações obtidas a partir da conversão de um json para um Dicionário</param>
        /// <param name="fieldName">O nome do campo cujo valor se deseja converter para uma lista. Deve corresponder ao parâmetro do objeto json</param>
        /// onde se encontra a string que vai ser convertida para lista.</param>
        public List<T> GetStringFieldAsList<T>(string fieldName)
        {
            if (!Configurations.TryGetValue(fieldName, out var fieldValue))
                throw new Exception($"Não foi encontrado o campo {fieldName}.");

            var createdList = fieldValue
                .ToString()
                .Split(new[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => ConvertValueToType<T>(s.Trim()))
                .ToList();

            return createdList;
        }

        #endregion Métodos

        #region Métodos Estáticos

        /// <summary>
        /// Encripta um texto adicionando um prefixo de forma que seja possível saber que esteja encriptado
        /// </summary>
        /// <param name="input">O texto que se deseja encriptar</param>
        /// <returns>O texto encriptado no formato "{prefixo}{texto encriptado}</returns>
        private static string EncryptField(string input)
        {
            // um campo vazio deve permanecer vazio
            if (string.IsNullOrWhiteSpace(input)) return "";

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(_encryptionKey);
                aesAlg.IV = _initializationVector;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(input);
                        }
                    }

                    return $"{_encryptionPrefix}{Convert.ToBase64String(msEncrypt.ToArray())}";
                }
            }
        }

        /// <summary>
        /// Obtem o texto original a partir de um texto encriptado
        /// </summary>
        /// <param name="input">O texto encriptado</param>
        /// <returns>Texto desencriptado</returns>
        private static string DecryptField(string input)
        {

            try
            {
                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = Encoding.UTF8.GetBytes(_encryptionKey);
                    aesAlg.IV = _initializationVector;

                    // Create a decryptor to perform the stream transform
                    ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                    // Create the streams used for decryption
                    using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(input)))
                    {
                        using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream
                                string decryptedData = srDecrypt.ReadToEnd();
                                return decryptedData;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ao tentar desencriptar um campo das configurações surgiu o seguinte erro: {ex.Message}");
                throw ex;
            }
        }

        /// <summary>
        /// Converte uma string para um determinado tipo.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value">Valor a ser convertido</param>
        /// <returns></returns>
        /// <exception cref="InvalidCastException"></exception>
        private static T ConvertValueToType<T>(object value)
        {
            // Se for um tipo Básico, usa-se o TypeDescriptor
            var converter = TypeDescriptor.GetConverter(typeof(T));

            try
            {
                if (converter != null && converter.CanConvertFrom(value.GetType()))
                    return (T)converter.ConvertFrom(value);

                return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(value));
            }
            catch (Exception ex)
            {
                throw new InvalidCastException($"Impossível converter o valor: '{value}' para o tipo: {typeof(T).Name}.", ex);
            }
        }

        #endregion Métodos Estáticos
    }
}
