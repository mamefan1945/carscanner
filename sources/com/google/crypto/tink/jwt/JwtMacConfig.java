package com.google.crypto.tink.jwt;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import defpackage.zo0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtMacConfig {
    public static final String JWT_HMAC_TYPE_URL;

    static {
        KeyManager keyManager = JwtHmacKeyManager.a;
        JWT_HMAC_TYPE_URL = "type.googleapis.com/google.crypto.tink.JwtHmacKey";
    }

    private JwtMacConfig() {
    }

    public static void register() throws GeneralSecurityException {
        JwtHmacKeyManager.register(true);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(zo0.a);
    }
}
