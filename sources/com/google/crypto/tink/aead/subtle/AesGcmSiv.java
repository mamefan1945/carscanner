package com.google.crypto.tink.aead.subtle;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.aead.AesGcmSivParameters;
import com.google.crypto.tink.util.SecretBytes;
import defpackage.kq0;
import defpackage.t4;
import defpackage.z4;
import java.security.GeneralSecurityException;
import javax.crypto.Cipher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmSiv implements Aead {
    public static final t4 b = new t4((byte) 3);
    public final Aead a;

    public AesGcmSiv(byte[] bArr) {
        this(com.google.crypto.tink.aead.internal.AesGcmSiv.create(AesGcmSivKey.builder().setKeyBytes(SecretBytes.copyFrom(bArr, InsecureSecretKeyAccess.get())).setParameters(AesGcmSivParameters.builder().setKeySizeBytes(bArr.length).setVariant(AesGcmSivParameters.Variant.NO_PREFIX).build()).build(), new z4((byte) 23)));
    }

    public static Cipher a() throws GeneralSecurityException {
        try {
            Cipher cipher = (Cipher) b.get();
            if (cipher != null) {
                return cipher;
            }
            throw new GeneralSecurityException("AES GCM SIV cipher is invalid.");
        } catch (IllegalStateException e) {
            kq0.m("AES GCM SIV cipher is not available or is invalid.", e);
            return null;
        }
    }

    public static Aead create(AesGcmSivKey aesGcmSivKey) {
        return com.google.crypto.tink.aead.internal.AesGcmSiv.create(aesGcmSivKey, new z4((byte) 23));
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] decrypt(byte[] bArr, byte[] bArr2) {
        return this.a.decrypt(bArr, bArr2);
    }

    @Override // com.google.crypto.tink.Aead
    public byte[] encrypt(byte[] bArr, byte[] bArr2) {
        return this.a.encrypt(bArr, bArr2);
    }

    private AesGcmSiv(Aead aead) {
        this.a = aead;
    }
}
