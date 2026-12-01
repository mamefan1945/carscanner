package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.Hex;
import com.google.crypto.tink.subtle.Random;
import com.google.crypto.tink.subtle.Validators;
import defpackage.b2;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;
import javax.crypto.Cipher;
import javax.crypto.spec.GCMParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmSiv implements Aead {
    public static final byte[] d = Hex.decode("7a806c");
    public static final byte[] e = Hex.decode("46bb91c3c5");
    public static final byte[] f = Hex.decode("36864200e0eaf5284d884a0e77d31646");
    public static final byte[] g = Hex.decode("bae8e37fc83441b16034566b");
    public static final byte[] h = Hex.decode("af60eb711bd85bc1e4d3e0a462e074eea428a8");
    public final ThrowingSupplier a;
    public final SecretKeySpec b;
    public final byte[] c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ThrowingSupplier<T> {
        Cipher get();
    }

    public AesGcmSiv(byte[] bArr, byte[] bArr2, ThrowingSupplier throwingSupplier) {
        this.c = bArr2;
        Validators.validateAesKeySize(bArr.length);
        this.b = new SecretKeySpec(bArr, "AES");
        this.a = throwingSupplier;
    }

    public static Aead create(AesGcmSivKey aesGcmSivKey, ThrowingSupplier<Cipher> throwingSupplier) {
        if (isAesGcmSivCipher(throwingSupplier.get())) {
            return new AesGcmSiv(aesGcmSivKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), aesGcmSivKey.getOutputPrefix().toByteArray(), throwingSupplier);
        }
        my1.k("Cipher does not implement AES GCM SIV.");
        return null;
    }

    public static boolean isAesGcmSivCipher(Cipher cipher) {
        try {
            byte[] bArr = g;
            cipher.init(2, new SecretKeySpec(f, "AES"), new GCMParameterSpec(128, bArr, 0, bArr.length));
            cipher.updateAAD(e);
            byte[] bArr2 = h;
            return Bytes.equal(cipher.doFinal(bArr2, 0, bArr2.length), d);
        } catch (GeneralSecurityException unused) {
            return false;
        }
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        int length = bArr.length;
        byte[] bArr3 = this.c;
        if (length < bArr3.length + 28) {
            p5.j("ciphertext too short");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        Cipher cipher = this.a.get();
        cipher.init(2, this.b, new GCMParameterSpec(128, bArr, bArr3.length, 12));
        if (bArr2 != null && bArr2.length != 0) {
            cipher.updateAAD(bArr2);
        }
        return cipher.doFinal(bArr, bArr3.length + 12, (bArr.length - bArr3.length) - 12);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        Cipher cipher = this.a.get();
        int length = bArr.length;
        byte[] bArr3 = this.c;
        if (length > 2147483619 - bArr3.length) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr3, bArr3.length + 12 + bArr.length + 16);
        byte[] bArrRandBytes = Random.randBytes(12);
        System.arraycopy(bArrRandBytes, 0, bArrCopyOf, bArr3.length, 12);
        cipher.init(1, this.b, new GCMParameterSpec(128, bArrRandBytes, 0, bArrRandBytes.length));
        if (bArr2 != null && bArr2.length != 0) {
            cipher.updateAAD(bArr2);
        }
        int iDoFinal = cipher.doFinal(bArr, 0, bArr.length, bArrCopyOf, bArr3.length + 12);
        if (iDoFinal == bArr.length + 16) {
            return bArrCopyOf;
        }
        throw new GeneralSecurityException(b2.k(iDoFinal - bArr.length, "encryption failed; AES-GCM-SIV tag must be 16 bytes, but got only ", " bytes"));
    }
}
