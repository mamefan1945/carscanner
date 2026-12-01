package com.google.crypto.tink.mac;

import com.google.crypto.tink.KeysetHandle;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.RegistryConfiguration;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class MacFactory {
    private MacFactory() {
    }

    @Deprecated
    public static Mac getPrimitive(KeysetHandle keysetHandle) {
        MacWrapper macWrapper = MacWrapper.a;
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(MacWrapper.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(MacWrapper.b);
        return (Mac) keysetHandle.getPrimitive(RegistryConfiguration.get(), Mac.class);
    }
}
