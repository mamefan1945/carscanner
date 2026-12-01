package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.config.internal.TinkFipsUtil;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.spec.AlgorithmParameterSpec;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class InsecureNonceAesGcmJce {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final int IV_SIZE_IN_BYTES = 12;
    public static final int TAG_SIZE_IN_BYTES = 16;
    public final SecretKey a;

    public InsecureNonceAesGcmJce(byte[] bArr) throws GeneralSecurityException {
        if (FIPS.isCompatible()) {
            this.a = AesGcmJceUtil.getSecretKey(bArr);
        } else {
            p5.j("Can not use AES-GCM in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
    }

    public byte[] decrypt(byte[] bArr, byte[] bArr2, int i, byte[] bArr3) throws GeneralSecurityException {
        if (bArr.length != 12) {
            p5.j("iv is wrong size");
            return null;
        }
        if (bArr2.length < i + 16) {
            p5.j("ciphertext too short");
            return null;
        }
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArr);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(2, this.a, params);
        if (bArr3 != null && bArr3.length != 0) {
            threadLocalCipher.updateAAD(bArr3);
        }
        return threadLocalCipher.doFinal(bArr2, i, bArr2.length - i);
    }

    public byte[] encrypt(byte[] bArr, byte[] bArr2, int i, byte[] bArr3) {
        if (bArr.length != 12) {
            p5.j("iv is wrong size");
            return null;
        }
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArr);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(1, this.a, params);
        if (bArr3 != null && bArr3.length != 0) {
            threadLocalCipher.updateAAD(bArr3);
        }
        int outputSize = threadLocalCipher.getOutputSize(bArr2.length);
        if (outputSize > Integer.MAX_VALUE - i) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArr4 = new byte[i + outputSize];
        if (threadLocalCipher.doFinal(bArr2, 0, bArr2.length, bArr4, i) == outputSize) {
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
