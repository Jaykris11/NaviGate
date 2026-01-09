using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using TrackMate.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using System.IO;

namespace TrackMate
{
    public class FirebaseService
    {
        // --- FIREBASE CONFIG ---
        private const string WebApiKey = "AIzaSyCkxjYgv3J7D28auhqehs7dvcdat8rIbtI";
        private const string AuthDomain = "trackmate-8fb8c.firebaseapp.com";
        private const string DbUrl = "https://trackmate-8fb8c-default-rtdb.firebaseio.com/";

        // --- CLOUDINARY CONFIG (Complete & Correct) ---
        private const string CloudName = "dt3bf6zlc";
        private const string ApiKey = "856615911472774";

        // *** YOUR SECRET IS NOW INSERTED HERE ***
        private const string ApiSecret = "GE3i_hhZ5tKX02OKRz04ZwFt2FI";

        private readonly FirebaseAuthClient _authClient;
        private readonly FirebaseClient _firebaseDb;
        private readonly Cloudinary _cloudinary;

        public FirebaseService()
        {
            // 1. Initialize Firebase
            var config = new FirebaseAuthConfig
            {
                ApiKey = WebApiKey,
                AuthDomain = AuthDomain,
                Providers = new FirebaseAuthProvider[] { new EmailProvider() }
            };
            _authClient = new FirebaseAuthClient(config);
            _firebaseDb = new FirebaseClient(DbUrl);

            // 2. Initialize Cloudinary (SIGNED MODE)
            // This setup uses your specific keys, so "Invalid Signature" and "Missing api_key" errors will disappear.
            var account = new Account(CloudName, ApiKey, ApiSecret);
            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }

        // --- IMAGE UPLOAD (Standard Signed Upload) ---
        public async Task<string> UploadImageAsync(Stream imageStream, string fileName)
        {
            try
            {
                imageStream.Position = 0;

                // Standard upload parameters
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(fileName, imageStream)
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return uploadResult.SecureUrl.ToString();
                }
                else
                {
                    // If this still fails, the error message will be very specific now
                    throw new Exception($"Cloudinary Error: {uploadResult.Error?.Message}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Upload Failed: {ex.Message}");
            }
        }

        // --- AUTHENTICATION ---
        public async Task<string> LoginAsync(AppUser user)
        {
            try
            {
                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(user.Email, user.Password);
                return userCredential.User.Info.Email;
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        // --- SUBMIT DATA ---
        public async Task<bool> SubmitRequestAsync<T>(T requestObject, string collectionName)
        {
            try
            {
                await _firebaseDb.Child("Requests").Child(collectionName).PostAsync(requestObject);
                return true;
            }
            catch { return false; }
        }

        // --- CHECK LIMITS ---
        public async Task<bool> CanSubmitRequest(string email)
        {
            try
            {
                var gate = await GetGatePassesAsync(email);
                var exit = await GetExitPassesAsync(email);
                var today = DateTime.Today;
                int countToday = gate.Count(x => x.RequestDate.Date == today) + exit.Count(x => x.RequestDate.Date == today);
                return countToday < 3;
            }
            catch { return true; }
        }

        // --- UPDATE STATUS ---
        public async Task<bool> UpdateStatusAsync(string collectionName, string key, string newStatus)
        {
            try
            {
                await _firebaseDb.Child("Requests").Child(collectionName).Child(key).Child("Status").PutAsync($"\"{newStatus}\"");
                return true;
            }
            catch { return false; }
        }

        // --- RETRIEVE DATA ---
        public async Task<List<AdmissionSlip>> GetAdmissionSlipsAsync(string email = null)
        {
            try
            {
                var items = await _firebaseDb.Child("Requests").Child("AdmissionSlip").OnceAsync<AdmissionSlip>();
                var list = items.Select(i => { i.Object.Key = i.Key; return i.Object; });
                if (!string.IsNullOrEmpty(email)) list = list.Where(x => x.StudentEmail == email);
                return list.OrderByDescending(x => x.RequestDate).ToList();
            }
            catch { return new List<AdmissionSlip>(); }
        }

        public async Task<List<GatePass>> GetGatePassesAsync(string email = null)
        {
            try
            {
                var items = await _firebaseDb.Child("Requests").Child("GatePass").OnceAsync<GatePass>();
                var list = items.Select(i => { i.Object.Key = i.Key; return i.Object; });
                if (!string.IsNullOrEmpty(email)) list = list.Where(x => x.StudentEmail == email);
                return list.OrderByDescending(x => x.RequestDate).ToList();
            }
            catch { return new List<GatePass>(); }
        }

        public async Task<List<ExitPass>> GetExitPassesAsync(string email = null)
        {
            try
            {
                var items = await _firebaseDb.Child("Requests").Child("ExitPass").OnceAsync<ExitPass>();
                var list = items.Select(i => { i.Object.Key = i.Key; return i.Object; });
                if (!string.IsNullOrEmpty(email)) list = list.Where(x => x.StudentEmail == email);
                return list.OrderByDescending(x => x.RequestDate).ToList();
            }
            catch { return new List<ExitPass>(); }
        }

        public async Task<List<LostAndFoundItem>> GetLostAndFoundItemsAsync()
        {
            try
            {
                var items = await _firebaseDb.Child("LostAndFound").OnceAsync<LostAndFoundItem>();
                return items.Select(i => i.Object).OrderByDescending(x => x.DateFound).ToList();
            }
            catch { return new List<LostAndFoundItem>(); }
        }
    }
}