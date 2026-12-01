package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EncryptThenAuthenticate;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements EciesDemHelper.Dem {
    public final AesCtrHmacAeadParameters a;
    public final int b;

    public a(AesCtrHmacAeadParameters aesCtrHmacAeadParameters) {
        this.a = aesCtrHmacAeadParameters;
        this.b = aesCtrHmacAeadParameters.getHmacKeySizeBytes() + aesCtrHmacAeadParameters.getAesKeySizeBytes();
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) {
        return Bytes.concat(bArr2, bArr3, d(bArr).encrypt(bArr4, EciesDemHelper.a));
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final int b() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] c(byte[] bArr, int i, byte[] bArr2) throws GeneralSecurityException {
        if (bArr2.length >= i) {
            return d(bArr).decrypt(Arrays.copyOfRange(bArr2, i, bArr2.length), EciesDemHelper.a);
        }
        p5.j("ciphertext too short");
        return null;
    }

    public final Aead d(byte[] bArr) {
        AesCtrHmacAeadParameters aesCtrHmacAeadParameters = this.a;
        return EncryptThenAuthenticate.create(AesCtrHmacAeadKey.builder().setParameters(aesCtrHmacAeadParameters).setAesKeyBytes(SecretBytes.copyFrom(Arrays.copyOf(bArr, aesCtrHmacAeadParameters.getAesKeySizeBytes()), InsecureSecretKeyAccess.get())).setHmacKeyBytes(SecretBytes.copyFrom(Arrays.copyOfRange(bArr, aesCtrHmacAeadParameters.getAesKeySizeBytes(), aesCtrHmacAeadParameters.getHmacKeySizeBytes() + aesCtrHmacAeadParameters.getAesKeySizeBytes()), InsecureSecretKeyAccess.get())).build());
    }
}
