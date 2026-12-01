package com.google.crypto.tink.hybrid.subtle;

import com.google.crypto.tink.HybridEncrypt;
import com.google.crypto.tink.aead.subtle.AeadFactory;
import com.google.crypto.tink.subtle.Hkdf;
import defpackage.b43;
import defpackage.jj1;
import java.math.BigInteger;
import java.nio.ByteBuffer;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import java.security.NoSuchAlgorithmException;
import java.security.SecureRandom;
import java.security.interfaces.RSAPublicKey;
import javax.crypto.BadPaddingException;
import javax.crypto.Cipher;
import javax.crypto.IllegalBlockSizeException;
import javax.crypto.NoSuchPaddingException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaKemHybridEncrypt implements HybridEncrypt {
    public final RSAPublicKey a;
    public final String b;
    public final byte[] c;
    public final AeadFactory d;

    public RsaKemHybridEncrypt(RSAPublicKey rSAPublicKey, String str, byte[] bArr, AeadFactory aeadFactory) throws GeneralSecurityException {
        b43.A(rSAPublicKey.getModulus());
        this.a = rSAPublicKey;
        this.b = str;
        this.c = bArr;
        this.d = aeadFactory;
    }

    @Override // com.google.crypto.tink.HybridEncrypt
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws BadPaddingException, NoSuchPaddingException, IllegalBlockSizeException, NoSuchAlgorithmException, InvalidKeyException {
        BigInteger bigInteger;
        RSAPublicKey rSAPublicKey = this.a;
        BigInteger modulus = rSAPublicKey.getModulus();
        int iBitLength = (modulus.bitLength() + 7) / 8;
        SecureRandom secureRandom = new SecureRandom();
        while (true) {
            bigInteger = new BigInteger(modulus.bitLength(), secureRandom);
            if (bigInteger.signum() > 0 && bigInteger.compareTo(modulus) < 0) {
                break;
            }
        }
        byte[] byteArray = bigInteger.toByteArray();
        if (byteArray.length != iBitLength) {
            byte[] bArr3 = new byte[iBitLength];
            if (byteArray.length == iBitLength + 1) {
                if (byteArray[0] != 0) {
                    jj1.h("Value is one-byte longer than the expected size, but its first byte is not 0");
                    return null;
                }
                System.arraycopy(byteArray, 1, bArr3, 0, iBitLength);
            } else {
                if (byteArray.length >= iBitLength) {
                    jj1.k("Value has invalid length, must be of length at most (%d + 1), but got %d", new Object[]{Integer.valueOf(iBitLength), Integer.valueOf(byteArray.length)});
                    return null;
                }
                System.arraycopy(byteArray, 0, bArr3, iBitLength - byteArray.length, byteArray.length);
            }
            byteArray = bArr3;
        }
        Cipher cipher = Cipher.getInstance("RSA/ECB/NoPadding");
        cipher.init(1, rSAPublicKey);
        byte[] bArrDoFinal = cipher.doFinal(byteArray);
        byte[] bArr4 = this.c;
        AeadFactory aeadFactory = this.d;
        byte[] bArrEncrypt = aeadFactory.createAead(Hkdf.computeHkdf(this.b, byteArray, bArr4, bArr2, aeadFactory.getKeySizeInBytes())).encrypt(bArr, b43.b);
        return ByteBuffer.allocate(bArrDoFinal.length + bArrEncrypt.length).put(bArrDoFinal).put(bArrEncrypt).array();
    }
}
