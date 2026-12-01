package com.google.crypto.tink.hybrid.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.subtle.AesSiv;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c implements EciesDemHelper.Dem {
    public final AesSivParameters a;
    public final int b;

    public c(AesSivParameters aesSivParameters) {
        this.a = aesSivParameters;
        this.b = aesSivParameters.getKeySizeBytes();
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) {
        return Bytes.concat(bArr2, bArr3, AesSiv.create(AesSivKey.builder().setParameters(this.a).setKeyBytes(SecretBytes.copyFrom(bArr, InsecureSecretKeyAccess.get())).build()).encryptDeterministically(bArr4, EciesDemHelper.a));
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final int b() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.internal.EciesDemHelper.Dem
    public final byte[] c(byte[] bArr, int i, byte[] bArr2) throws GeneralSecurityException {
        if (bArr2.length >= i) {
            return AesSiv.create(AesSivKey.builder().setParameters(this.a).setKeyBytes(SecretBytes.copyFrom(bArr, InsecureSecretKeyAccess.get())).build()).decryptDeterministically(Arrays.copyOfRange(bArr2, i, bArr2.length), EciesDemHelper.a);
        }
        p5.j("ciphertext too short");
        return null;
    }
}
