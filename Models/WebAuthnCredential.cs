namespace HModule.Models
{
    public class WebAuthnCredential
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = null!;
        public byte[] CredentialId { get; set; } = null!;
        public byte[] PublicKey { get; set; } = null!;
        public uint SignatureCounter { get; set; }
        public string AttestationFormat { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public User User { get; set; } = null!;
    }
}