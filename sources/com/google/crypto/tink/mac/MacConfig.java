package com.google.crypto.tink.mac;

import com.google.crypto.tink.config.TinkFips;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.proto.RegistryConfig;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MacConfig {
    public static final String HMAC_TYPE_URL = "type.googleapis.com/google.crypto.tink.HmacKey";

    @Deprecated
    public static final RegistryConfig LATEST;

    @Deprecated
    public static final RegistryConfig TINK_1_0_0;

    @Deprecated
    public static final RegistryConfig TINK_1_1_0;

    static {
        RegistryConfig defaultInstance = RegistryConfig.getDefaultInstance();
        TINK_1_0_0 = defaultInstance;
        TINK_1_1_0 = defaultInstance;
        LATEST = defaultInstance;
        try {
            init();
        } catch (GeneralSecurityException e) {
            throw new ExceptionInInitializerError(e);
        }
    }

    private MacConfig() {
    }

    @Deprecated
    public static void init() {
        register();
    }

    public static void register() {
        MacWrapper macWrapper = MacWrapper.a;
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(MacWrapper.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(MacWrapper.b);
        ChunkedMacWrapper chunkedMacWrapper = ChunkedMacWrapper.a;
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(ChunkedMacWrapper.a);
        HmacKeyManager.register(true);
        if (TinkFips.useOnlyFips()) {
            return;
        }
        AesCmacKeyManager.register(true);
    }

    @Deprecated
    public static void registerStandardKeyTypes() {
        register();
    }
}
