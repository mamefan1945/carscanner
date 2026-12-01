package com.google.crypto.tink.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.internal.AesGcmJceUtil;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.Util;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.spec.AlgorithmParameterSpec;
import java.util.Arrays;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class AesGcmJce implements Aead {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public final SecretKey a;
    public final byte[] b;

    private AesGcmJce(byte[] bArr, com.google.crypto.tink.util.Bytes bytes) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use AES-GCM in FIPS-mode, as BoringCrypto module is not available.");
            throw null;
        }
        this.a = AesGcmJceUtil.getSecretKey(bArr);
        this.b = bytes.toByteArray();
    }

    public static Aead create(AesGcmKey aesGcmKey) throws GeneralSecurityException {
        if (aesGcmKey.getParameters().getIvSizeBytes() != 12) {
            throw new GeneralSecurityException("Expected IV Size 12, got " + aesGcmKey.getParameters().getIvSizeBytes());
        }
        if (aesGcmKey.getParameters().getTagSizeBytes() == 16) {
            return new AesGcmJce(aesGcmKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), aesGcmKey.getOutputPrefix());
        }
        throw new GeneralSecurityException("Expected tag Size 16, got " + aesGcmKey.getParameters().getTagSizeBytes());
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr == null) {
            cs.h("ciphertext is null");
            return null;
        }
        int length = bArr.length;
        byte[] bArr3 = this.b;
        if (length < bArr3.length + 28) {
            p5.j("ciphertext too short");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArr, bArr3.length, 12);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(2, this.a, params);
        if (bArr2 != null && bArr2.length != 0) {
            threadLocalCipher.updateAAD(bArr2);
        }
        return threadLocalCipher.doFinal(bArr, bArr3.length + 12, (bArr.length - bArr3.length) - 12);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr == null) {
            cs.h("plaintext is null");
            return null;
        }
        byte[] bArrRandBytes = Random.randBytes(12);
        AlgorithmParameterSpec params = AesGcmJceUtil.getParams(bArrRandBytes);
        Cipher threadLocalCipher = AesGcmJceUtil.getThreadLocalCipher();
        threadLocalCipher.init(1, this.a, params);
        if (bArr2 != null && bArr2.length != 0) {
            threadLocalCipher.updateAAD(bArr2);
        }
        int outputSize = threadLocalCipher.getOutputSize(bArr.length);
        byte[] bArr3 = this.b;
        if (outputSize > 2147483635 - bArr3.length) {
            p5.j("plaintext too long");
            return null;
        }
        byte[] bArrCopyOf = Arrays.copyOf(bArr3, bArr3.length + 12 + outputSize);
        System.arraycopy(bArrRandBytes, 0, bArrCopyOf, bArr3.length, 12);
        if (threadLocalCipher.doFinal(bArr, 0, bArr.length, bArrCopyOf, bArr3.length + 12) == outputSize) {
            return bArrCopyOf;
        }
        p5.j("not enough data written");
        return null;
    }

    public AesGcmJce(byte[] bArr) {
        this(bArr, com.google.crypto.tink.util.Bytes.copyFrom(new byte[0]));
    }
}
