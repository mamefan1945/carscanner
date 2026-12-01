package com.google.crypto.tink.signature;

import com.google.crypto.tink.KeysetHandle;
import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.RegistryConfiguration;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class PublicKeyVerifyFactory {
    private PublicKeyVerifyFactory() {
    }

    @Deprecated
    public static PublicKeyVerify getPrimitive(KeysetHandle keysetHandle) {
        PublicKeyVerifyWrapper publicKeyVerifyWrapper = PublicKeyVerifyWrapper.a;
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveWrapper(PublicKeyVerifyWrapper.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(PublicKeyVerifyWrapper.b);
        return (PublicKeyVerify) keysetHandle.getPrimitive(RegistryConfiguration.get(), PublicKeyVerify.class);
    }
}
