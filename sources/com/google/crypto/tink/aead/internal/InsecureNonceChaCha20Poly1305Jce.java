package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidKeyException;
import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class InsecureNonceChaCha20Poly1305Jce {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility b = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS;
    public final SecretKeySpec a;

    public InsecureNonceChaCha20Poly1305Jce(byte[] bArr) throws GeneralSecurityException {
        if (!b.isCompatible()) {
            p5.j("Can not use ChaCha20Poly1305 in FIPS-mode.");
            throw null;
        }
        if (!isSupported()) {
            p5.j("JCE does not support algorithm: ChaCha20-Poly1305");
            throw null;
        }
        if (bArr.length != 32) {
            throw new InvalidKeyException("The key length in bytes must be 32.");
        }
        this.a = new SecretKeySpec(bArr, "ChaCha20");
    }

    public static InsecureNonceChaCha20Poly1305Jce create(byte[] bArr) {
        return new InsecureNonceChaCha20Poly1305Jce(bArr);
    }

    public static boolean isSupported() {
        return ChaCha20Poly1305Jce.a() != null;
    }

    public byte[] decrypt(byte[] bArr, byte[] bArr2, int i, byte[] bArr3) throws GeneralSecurityException {
        if (bArr2 == null) {
            cs.h("ciphertext is null");
            return null;
        }
        if (bArr.length != 12) {
            p5.j("nonce length must be 12 bytes.");
            return null;
        }
        if (bArr2.length < i + 16) {
            p5.j("ciphertext too short");
            return null;
        }
        IvParameterSpec ivParameterSpec = new IvParameterSpec(bArr);
        Cipher cipherA = ChaCha20Poly1305Jce.a();
        cipherA.init(2, this.a, ivParameterSpec);
        if (bArr3 != null && bArr3.length != 0) {
            cipherA.updateAAD(bArr3);
        }
        return cipherA.doFinal(bArr2, i, bArr2.length - i);
    }

    public byte[] encrypt(byte[] bArr, byte[] bArr2, int i, byte[] bArr3) throws GeneralSecurityException {
        if (bArr2 == null) {
            cs.h("plaintext is null");
            return null;
        }
        if (bArr.length != 12) {
            p5.j("nonce length must be 12 bytes.");
            return null;
        }
        IvParameterSpec ivParameterSpec = new IvParameterSpec(bArr);
        Cipher cipherA = ChaCha20Poly1305Jce.a();
        cipherA.init(1, this.a, ivParameterSpec);
        if (bArr3 != null && bArr3.length != 0) {
            cipherA.updateAAD(bArr3);
        }
        int outputSize = cipherA.getOutputSize(bArr2.length);
        if (outputSize > Integer.MAX_VALUE - i) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArr4 = new byte[i + outputSize];
        if (cipherA.doFinal(bArr2, 0, bArr2.length, bArr4, i) == outputSize) {
            return bArr4;
        }
        p5.j("not enough data written");
        return null;
    }

    public byte[] decrypt(byte[] bArr, byte[] bArr2, byte[] bArr3) {
        return decrypt(bArr, bArr2, 0, bArr3);
    }

    public byte[] encrypt(byte[] bArr, byte[] bArr2, byte[] bArr3) {
        return encrypt(bArr, bArr2, 0, bArr3);
    }
}
