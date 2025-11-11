using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xbox_API.Models;

namespace Xbox_API
{
    public class XboxAPI
    {
        private static readonly Random _rnd = new Random();
        private readonly HttpClient _client = new HttpClient();
        private readonly string _apikey;
        public XboxAPI(string apikey)
        {
            _apikey = apikey;
            _client.DefaultRequestHeaders.Add("Authorization", apikey);
            _client.DefaultRequestHeaders.Add("x-xbl-contract-version", "107");
            _client.DefaultRequestHeaders.Add("Accept-Language", "json");
        }

        public async Task<Xbox_API.Models.GameData> GetGameDataAsync(Guid name, Guid scid, string templateName)
        {
            var anon = new
            {
                sessionRef = new
                {
                    name = name,
                    scid = scid,
                    templateName = templateName
                },
                type = "activity",
                version = 1
            };
            var json = JsonConvert.SerializeObject(anon);
            var response = await _client.PostAsync($"https://sessiondirectory.xboxlive.com/handles",
                new StringContent(json));
            var content = await response.Content.ReadAsStringAsync();
            return GameData.FromJson(content);
        }

        public async Task<Sessions> GetSessionInfo(string xuid)
        {
            var anon = new
            {
                global = true,

                owners = new
                {
                    xuids = new[]
                    {
                        xuid
                    }
                },
                type = "activity",
            };
            var json = JsonConvert.SerializeObject(anon);
            var response = await _client.PostAsync($"https://sessiondirectory.xboxlive.com/handles/query?include=relatedInfo&followed=true",
                new StringContent(json));
            var content = await response.Content.ReadAsStringAsync();
            return Sessions.FromJson(content);
        }
        public async Task<Models.GameLobby> GetGameLobbyAsync(Guid guid)
        {
            var response = await _client.GetAsync($"https://sessiondirectory.xboxlive.com/handles/{guid}/session?nocommit=true");
            var resp = await response.Content.ReadAsStringAsync();
            return GameLobby.FromJson(await response.Content.ReadAsStringAsync());
        }
        public async Task<Models.Profile> GetProfileAsync()
        {
            _client.DefaultRequestHeaders.Remove("x-xbl-contract-version");
            _client.DefaultRequestHeaders.Add("x-xbl-contract-version", "2");
            var response = await _client.GetAsync($"https://profile.xboxlive.com/users/me/profile/settings?settings=Gamertag");
            response.EnsureSuccessStatusCode();
            _client.DefaultRequestHeaders.Remove("x-xbl-contract-version");
            _client.DefaultRequestHeaders.Add("x-xbl-contract-version", "107");
            return Profile.FromJson(await response.Content.ReadAsStringAsync());
        }

        public async Task<bool> SpoofIP(Guid handle, string ip, ushort port)
        {
            var anon = new
            {
                members = new
                {
                    me = new
                    {
                        properties = new
                        {
                            system = new
                            {
                                secureDeviceAddress = GetSecureDeviceAddress(ip, port)
                            }
                        }
                    }
                }
            };
            var json = JsonConvert.SerializeObject(anon);
            var response = await _client.PutAsync($"https://sessiondirectory.xboxlive.com/handles/{handle}/session",
                new StringContent(json));
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> SessionKill(Guid handle)
        {
            var anon = new
            {
                members = new
                {
                    me = new
                    {
                        properties = new
                        {
                            system = new
                            {
                                active = false
                            }
                        }
                    }
                }
            };
            var json = JsonConvert.SerializeObject(anon);
            var response = await _client.PutAsync($"https://sessiondirectory.xboxlive.com/handles/{handle}/session",
                new StringContent(json));
            return response.IsSuccessStatusCode;
        }
        private static string GetSecureDeviceAddress(string ipAddress, ushort port)
        {
            var secureDeviceAddressBuffer = new byte[39];

            _rnd.NextBytes(secureDeviceAddressBuffer);

            var initialReplacementBuffer = new byte[]
            {
                1, 0
            };

            Array.Copy(initialReplacementBuffer, 0, secureDeviceAddressBuffer, 0, 2);

            var replacementBuffer = new byte[]
            {
                32, 1, 0, 0
            };

            Array.Copy(replacementBuffer, 0, secureDeviceAddressBuffer, 19, 4);

            var portIndexes = PortBytes(port);

            var ipAddressArray = ipAddress.Split('.').Select(n => Convert.ToInt32(n)).ToArray();

            for (var i = 0; i < ipAddressArray.Length; i++)
            {
                if (i < 2)
                {
                    secureDeviceAddressBuffer[30 - i] = Convert.ToByte(portIndexes[i]);
                }

                secureDeviceAddressBuffer[31 + i] = Convert.ToByte(0xFF - ipAddressArray[i]);
            }

            return Convert.ToBase64String(secureDeviceAddressBuffer);
        }

        private static int[] PortBytes(int port)
        {
            var offset = port / (1 + 0xFF);

            var n1 = 0xFF - (port - (offset * (1 + 0xFF)));
            var n2 = 0xFF - offset;

            return new[]
            {
                n1, n2
            };
        }
    }
}