using NavegacaoTelas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace NavegacaoTelas.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:5073/";
        public AuthService()
        {
            _httpClient = new HttpClient();
        }
        public async Task<AuthResponse> CadastrarUsuarioAsync(CadastroRequest dadosUsuario)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/cadastrar", dadosUsuario);
               if (response.IsSuccessStatusCode)
                {
                    AuthResponse? resul = await response.Content.ReadFromJsonAsync<AuthResponse>();
                    return resul!;
                }
                var erro = await response.Content.ReadAsStringAsync();
                throw new Exception(erro);

            }
            catch (Exception erro)
            {
                throw new Exception($"Erro no cadastro do usuário: {erro.Message}");
            }
        }
        public async Task<AuthResponse> LoginAsync(LoginRequest dadosLogin)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/login", dadosLogin);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
                    return result!;
                }
                var erro = await response.Content.ReadAsStringAsync();
                throw new Exception(erro);
            } catch (Exception erro)
            {
                throw new Exception($"Erro ao realizar login: {erro.Message}");
            }
        }
    }
}
