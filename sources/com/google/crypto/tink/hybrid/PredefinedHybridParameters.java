package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.internal.TinkBugException;
import defpackage.t31;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PredefinedHybridParameters {
    public static final EciesParameters ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM = (EciesParameters) TinkBugException.exceptionIsBug(new t31((byte) 16));
    public static final EciesParameters ECIES_P256_HKDF_HMAC_SHA256_AES128_GCM_COMPRESSED_WITHOUT_PREFIX = (EciesParameters) TinkBugException.exceptionIsBug(new t31((byte) 17));
    public static final EciesParameters ECIES_P256_HKDF_HMAC_SHA256_AES128_CTR_HMAC_SHA256 = (EciesParameters) TinkBugException.exceptionIsBug(new t31((byte) 18));

    private PredefinedHybridParameters() {
    }
}
