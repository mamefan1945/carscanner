package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.internal.AesGcmJceUtil;
import com.google.crypto.tink.subtle.Random;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.spec.AlgorithmParameterSpec;
import java.util.Arrays;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements EciesDemHelper.Dem {
    public final int a;

    public b(AesGcmParameters aesGcmParameters) throws GeneralSecurityException {
        if (aesGcmParameters.getIvSizeBytes() != 12) {
            p5.j("invalid IV size");
            throw null;
        }
        if (aesGcmParameters.getTagSizeBytes() != 16) {
            p5.j("invalid tag size");
            throw null;
        }
        if (aesGcmParameters.getVariant() == AesGcmParameters.Variant.NO_PREFIX) {
            this.a = aesGcmParameters.getKeySizeBytes();
        } else {
            p5.j("invalid variant");
            throw null;
        }
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) throws GeneralSecurityException {
        if (bArr.length != this.a) {
            p5.j("invalid key size");
            return null;
        }
        SecretKey secretKey = AesGcmJceUtil.getSecretKey(bArr);
        byte[] bArrRandBytes = Random.randBytes(12);
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArrRandBytes);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(1, secretKey, params);
        int outputSize = threadLocalCipher.getOutputSize(bArr4.length);
        int length = bArr2.length + bArr3.length;
        if (outputSize > 2147483635 - length) {
            p5.j("plaintext too long");
            return null;
        }
        int i = length + 12;
        byte[] bArrCopyOf = Arrays.copyOf(bArr2, i + outputSize);
        System.arraycopy(bArr3, 0, bArrCopyOf, bArr2.length, bArr3.length);
        System.arraycopy(bArrRandBytes, 0, bArrCopyOf, length, 12);
        if (threadLocalCipher.doFinal(bArr4, 0, bArr4.length, bArrCopyOf, i) == outputSize) {
            return bArrCopyOf;
        }
        p5.j("not enough data written");
        return null;
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final int b() {
        return this.a;
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] c(byte[] bArr, int i, byte[] bArr2) throws GeneralSecurityException {
        if (bArr2.length < i) {
            p5.j("ciphertext too short");
            return null;
        }
        if (bArr.length != this.a) {
            p5.j("invalid key size");
            return null;
        }
        SecretKey secretKey = AesGcmJceUtil.getSecretKey(bArr);
        int i2 = i + 12;
        if (bArr2.length < i + 28) {
            p5.j("ciphertext too short");
            return null;
        }
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArr2, i, 12);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(2, secretKey, params);
        return threadLocalCipher.doFinal(bArr2, i2, (bArr2.length - i) - 12);
    }
}
