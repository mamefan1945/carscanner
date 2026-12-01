package com.google.crypto.tink.prf;

import com.google.crypto.tink.config.TinkFips;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PrfConfig {
    public static final String HMAC_PRF_TYPE_URL;
    public static final String PRF_TYPE_URL;

    static {
        PrimitiveConstructor primitiveConstructor = HkdfPrfKeyManager.a;
        PRF_TYPE_URL = "type.googleapis.com/google.crypto.tink.HkdfPrfKey";
        PrimitiveConstructor primitiveConstructor2 = HmacPrfKeyManager.a;
        HMAC_PRF_TYPE_URL = "type.googleapis.com/google.crypto.tink.HmacPrfKey";
    }

    private PrfConfig() {
    }

    public static void register() throws GeneralSecurityException {
        PrfSetWrapper.register();
        HmacPrfKeyManager.register(true);
        if (TinkFips.useOnlyFips()) {
            return;
        }
        AesCmacPrfKeyManager.register(true);
        HkdfPrfKeyManager.register(true);
    }
}
