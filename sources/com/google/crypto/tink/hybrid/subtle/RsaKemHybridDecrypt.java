package com.google.crypto.tink.hybrid.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.HybridDecrypt;
import com.google.crypto.tink.aead.subtle.AeadFactory;
import com.google.crypto.tink.subtle.Hkdf;
import defpackage.b43;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.interfaces.RSAPrivateKey;
import javax.crypto.Cipher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaKemHybridDecrypt implements HybridDecrypt {
    public final RSAPrivateKey a;
    public final String b;
    public final byte[] c;
    public final AeadFactory d;

    public RsaKemHybridDecrypt(RSAPrivateKey rSAPrivateKey, String str, byte[] bArr, AeadFactory aeadFactory) throws GeneralSecurityException {
        b43.A(rSAPrivateKey.getModulus());
        this.a = rSAPrivateKey;
        this.c = bArr;
        this.b = str;
        this.d = aeadFactory;
    }

    @Override // com.google.crypto.tink.HybridDecrypt
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        RSAPrivateKey rSAPrivateKey = this.a;
        int iBitLength = (rSAPrivateKey.getModulus().bitLength() + 7) / 8;
        if (bArr.length < iBitLength) {
            throw new GeneralSecurityException(String.format("Ciphertext must be of at least size %d bytes, but got %d", Integer.valueOf(iBitLength), Integer.valueOf(bArr.length)));
        }
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(bArr);
        byte[] bArr3 = new byte[iBitLength];
        byteBufferWrap.get(bArr3);
        Cipher cipher = Cipher.getInstance("RSA/ECB/NoPadding");
        cipher.init(2, rSAPrivateKey);
        byte[] bArrDoFinal = cipher.doFinal(bArr3);
        byte[] bArr4 = this.c;
        AeadFactory aeadFactory = this.d;
        Aead aeadCreateAead = aeadFactory.createAead(Hkdf.computeHkdf(this.b, bArrDoFinal, bArr4, bArr2, aeadFactory.getKeySizeInBytes()));
        byte[] bArr5 = new byte[byteBufferWrap.remaining()];
        byteBufferWrap.get(bArr5);
        return aeadCreateAead.decrypt(bArr5, b43.b);
    }
}
