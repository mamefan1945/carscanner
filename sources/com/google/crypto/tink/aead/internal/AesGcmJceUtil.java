package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.Validators;
import defpackage.t4;
import java.security.spec.AlgorithmParameterSpec;
import javax.crypto.Cipher;
import javax.crypto.SecretKey;
import javax.crypto.spec.GCMParameterSpec;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmJceUtil {
    public static final int IV_SIZE_IN_BYTES = 12;
    public static final int TAG_SIZE_IN_BYTES = 16;
    public static final t4 a = new t4((byte) 2);

    private AesGcmJceUtil() {
    }

    public static AlgorithmParameterSpec getParams(byte[] bArr, int i, int i2) {
        Integer androidApiLevel = Util.getAndroidApiLevel();
        return (androidApiLevel == null || androidApiLevel.intValue() > 19) ? new GCMParameterSpec(128, bArr, i, i2) : new IvParameterSpec(bArr, i, i2);
    }

    public static SecretKey getSecretKey(byte[] bArr) {
        Validators.validateAesKeySize(bArr.length);
        return new SecretKeySpec(bArr, "AES");
    }

    public static Cipher getThreadLocalCipher() {
        return (Cipher) a.get();
    }

    public static AlgorithmParameterSpec getParams(byte[] bArr) {
        return getParams(bArr, 0, bArr.length);
    }
}
