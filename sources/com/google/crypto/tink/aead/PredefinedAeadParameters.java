package com.google.crypto.tink.aead;

import com.google.crypto.tink.internal.TinkBugException;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PredefinedAeadParameters {
    public static final XAesGcmParameters XAES_256_GCM_160_BIT_NONCE_NO_PREFIX;

    @Deprecated
    public static final XAesGcmParameters X_AES_GCM_8_BYTE_SALT_NO_PREFIX;
    public static final AesGcmParameters AES128_GCM = (AesGcmParameters) TinkBugException.exceptionIsBug(new t31((byte) 6));
    public static final AesGcmParameters AES256_GCM = (AesGcmParameters) TinkBugException.exceptionIsBug(new t31((byte) 7));
    public static final AesEaxParameters AES128_EAX = (AesEaxParameters) TinkBugException.exceptionIsBug(new t31((byte) 8));
    public static final AesEaxParameters AES256_EAX = (AesEaxParameters) TinkBugException.exceptionIsBug(new t31((byte) 9));
    public static final AesCtrHmacAeadParameters AES128_CTR_HMAC_SHA256 = (AesCtrHmacAeadParameters) TinkBugException.exceptionIsBug(new t31((byte) 10));
    public static final AesCtrHmacAeadParameters AES256_CTR_HMAC_SHA256 = (AesCtrHmacAeadParameters) TinkBugException.exceptionIsBug(new t31((byte) 11));
    public static final ChaCha20Poly1305Parameters CHACHA20_POLY1305 = ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.TINK);
    public static final XChaCha20Poly1305Parameters XCHACHA20_POLY1305 = XChaCha20Poly1305Parameters.create(XChaCha20Poly1305Parameters.Variant.TINK);
    public static final XAesGcmParameters XAES_256_GCM_192_BIT_NONCE = (XAesGcmParameters) TinkBugException.exceptionIsBug(new t31((byte) 12));
    public static final XAesGcmParameters XAES_256_GCM_192_BIT_NONCE_NO_PREFIX = (XAesGcmParameters) TinkBugException.exceptionIsBug(new t31((byte) 13));

    static {
        XAesGcmParameters xAesGcmParameters = (XAesGcmParameters) TinkBugException.exceptionIsBug(new t31((byte) 14));
        XAES_256_GCM_160_BIT_NONCE_NO_PREFIX = xAesGcmParameters;
        X_AES_GCM_8_BYTE_SALT_NO_PREFIX = xAesGcmParameters;
    }

    private PredefinedAeadParameters() {
    }
}
