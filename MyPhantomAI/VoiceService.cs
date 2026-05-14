using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MyPhantomAI
{
    /// <summary>
    /// Voice service integrating with Rime.ai for text-to-speech and speech-to-text
    /// </summary>
    public class VoiceService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly string _apiKey = AppConfig.RIME_AI_API_KEY;
        private readonly string _baseUrl = AppConfig.RIME_AI_BASE_URL;

        public event EventHandler<string>? SynthesisComplete;
        public event EventHandler<string>? RecognitionComplete;
        public event EventHandler<Exception>? Error;

        /// <summary>
        /// Synthesize text to speech using Rime.ai
        /// </summary>
        public async Task<byte[]?> SynthesizeAsync(string text, string voiceId = "nova", float speed = 1.0f)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AppConfig.RIME_AI_API_KEY) || 
                    AppConfig.RIME_AI_API_KEY.Contains("YOUR_"))
                {
                    Error?.Invoke(this, new Exception("Rime.ai API key not configured"));
                    return null;
                }

                var request = new
                {
                    text = text,
                    voice_id = voiceId,
                    speed = speed
                };

                using var content = new StringContent(
                    JsonConvert.SerializeObject(request),
                    Encoding.UTF8,
                    "application/json");

                content.Headers.Add("Authorization", $"Bearer {_apiKey}");

                var response = await _httpClient.PostAsync(
                    $"{_baseUrl}/synthesis",
                    content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Error?.Invoke(this, new Exception($"Rime.ai error: {error}"));
                    return null;
                }

                var audioBytes = await response.Content.ReadAsByteArrayAsync();
                SynthesisComplete?.Invoke(this, voiceId);
                return audioBytes;
            }
            catch (Exception ex)
            {
                Error?.Invoke(this, ex);
                return null;
            }
        }

        /// <summary>
        /// Get available voice options from Rime.ai
        /// </summary>
        public List<VoiceOption> GetAvailableVoices()
        {
            return AppConfig.VOICE_OPTIONS;
        }

        /// <summary>
        /// Recognize speech from audio bytes using Rime.ai
        /// </summary>
        public async Task<string?> RecognizeAsync(byte[] audioBytes)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AppConfig.RIME_AI_API_KEY) || 
                    AppConfig.RIME_AI_API_KEY.Contains("YOUR_"))
                {
                    Error?.Invoke(this, new Exception("Rime.ai API key not configured"));
                    return null;
                }

                using var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(audioBytes), "audio", "audio.wav");

                var request = _httpClient.PostAsync($"{_baseUrl}/recognition", content);
                request.Result.Headers.Add("Authorization", $"Bearer {_apiKey}");

                var response = await request;

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Error?.Invoke(this, new Exception($"Rime.ai error: {error}"));
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(json)!;
                string recognizedText = result.text;

                RecognitionComplete?.Invoke(this, recognizedText);
                return recognizedText;
            }
            catch (Exception ex)
            {
                Error?.Invoke(this, ex);
                return null;
            }
        }

        /// <summary>
        /// Save audio bytes to a file
        /// </summary>
        public bool SaveAudio(byte[] audioBytes, string filePath)
        {
            try
            {
                File.WriteAllBytes(filePath, audioBytes);
                return true;
            }
            catch (Exception ex)
            {
                Error?.Invoke(this, ex);
                return false;
            }
        }

        /// <summary>
        /// Load audio bytes from a file
        /// </summary>
        public byte[]? LoadAudio(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;
                return File.ReadAllBytes(filePath);
            }
            catch (Exception ex)
            {
                Error?.Invoke(this, ex);
                return null;
            }
        }
    }
}
