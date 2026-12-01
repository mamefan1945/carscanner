package com.google.crypto.tink.aead.internal;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.XAesGcmKey;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.subtle.PrfAesCmac;
import com.google.crypto.tink.subtle.Random;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class XAesGcm implements Aead {
    public final byte[] a;
    public final int b;
    public final PrfAesCmac c;

    public XAesGcm(byte[] bArr, Bytes bytes, int i) {
        this.c = new PrfAesCmac(bArr);
        this.a = bytes.toByteArray();
        this.b = i;
    }

    public static Aead create(XAesGcmKey xAesGcmKey) throws GeneralSecurityException {
        if (xAesGcmKey.getParameters().getSaltSizeBytes() >= 8 && xAesGcmKey.getParameters().getSaltSizeBytes() <= 12) {
            return new XAesGcm(xAesGcmKey.getKeyBytes().toByteArray(InsecureSecretKeyAccess.get()), xAesGcmKey.getOutputPrefix(), xAesGcmKey.getParameters().getSaltSizeBytes());
        }
        p5.j("invalid salt size");
        return null;
    }

    public final byte[] a(byte[] bArr) throws GeneralSecurityException {
        byte[] bArr2 = {0, 1, 88, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0};
        byte[] bArr3 = {0, 2, 88, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0};
        if (bArr.length > 12 || bArr.length < 8) {
            p5.j("invalid salt size");
            return null;
        }
        System.arraycopy(bArr, 0, bArr2, 4, bArr.length);
        System.arraycopy(bArr, 0, bArr3, 4, bArr.length);
        byte[] bArr4 = new byte[32];
        PrfAesCmac prfAesCmac = this.c;
        System.arraycopy(prfAesCmac.compute(bArr2, 16), 0, bArr4, 0, 16);
        System.arraycopy(prfAesCmac.compute(bArr3, 16), 0, bArr4, 16, 16);
        return bArr4;
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        if (bArr == null) {
            cs.h("ciphertext is null");
            return null;
        }
        int length = bArr.length;
        byte[] bArr3 = this.a;
        int length2 = bArr3.length;
        int i = this.b;
        if (length < length2 + i + 28) {
            p5.j("ciphertext too short");
            return null;
        }
        if (!Util.isPrefix(bArr3, bArr)) {
            p5.j("Decryption failed (OutputPrefix mismatch).");
            return null;
        }
        int length3 = bArr3.length + i;
        InsecureNonceAesGcmJce insecureNonceAesGcmJce = new InsecureNonceAesGcmJce(a(Arrays.copyOfRange(bArr, bArr3.length, length3)));
        int i2 = length3 + 12;
        return insecureNonceAesGcmJce.decrypt(Arrays.copyOfRange(bArr, length3, i2), bArr, i2, bArr2);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        if (bArr == null) {
            cs.h("plaintext is null");
            return null;
        }
        int i = this.b;
        byte[] bArrRandBytes = Random.randBytes(i + 12);
        byte[] bArrCopyOf = Arrays.copyOf(bArrRandBytes, i);
        byte[] bArrCopyOfRange = Arrays.copyOfRange(bArrRandBytes, i, i + 12);
        InsecureNonceAesGcmJce insecureNonceAesGcmJce = new InsecureNonceAesGcmJce(a(bArrCopyOf));
        byte[] bArr3 = this.a;
        byte[] bArrEncrypt = insecureNonceAesGcmJce.encrypt(bArrCopyOfRange, bArr, bArr3.length + i + bArrCopyOfRange.length, bArr2);
        System.arraycopy(bArr3, 0, bArrEncrypt, 0, bArr3.length);
        System.arraycopy(bArrRandBytes, 0, bArrEncrypt, bArr3.length, bArrRandBytes.length);
        return bArrEncrypt;
    }
}
