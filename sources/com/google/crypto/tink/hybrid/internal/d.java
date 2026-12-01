package com.google.crypto.tink.hybrid.internal;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements X25519 {
    @Override // com.google.crypto.tink.hybrid.internal.X25519
    public final byte[] computeSharedSecret(byte[] bArr, byte[] bArr2) {
        return com.google.crypto.tink.subtle.X25519.computeSharedSecret(bArr, bArr2);
    }

    @Override // com.google.crypto.tink.hybrid.internal.X25519
    public final X25519.KeyPair generateKeyPair() {
        byte[] bArrGeneratePrivateKey = com.google.crypto.tink.subtle.X25519.generatePrivateKey();
        return new X25519.KeyPair(bArrGeneratePrivateKey, com.google.crypto.tink.subtle.X25519.publicFromPrivate(bArrGeneratePrivateKey));
    }
}
