package com.google.crypto.tink.prf;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.prf.internal.AesCmacPrfProtoSerialization;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.p5;
import defpackage.z3;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacPrfKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new z3(6), AesCmacPrfKey.class, Prf.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.AesCmacPrfKey", Prf.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesCmacPrfKey.parser());
    public static final e4 c = new e4(1);

    private AesCmacPrfKeyManager() {
    }

    public static final KeyTemplate aes256CmacTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 5));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES CMAC PRF is not supported in FIPS mode");
            return;
        }
        AesCmacPrfProtoSerialization.register();
        MutableKeyCreationRegistry.globalInstance().add(c, AesCmacPrfParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        AesCmacPrfParameters aesCmacPrfParameters = PredefinedPrfParameters.AES_CMAC_PRF;
        map.put("AES256_CMAC_PRF", aesCmacPrfParameters);
        map.put("AES_CMAC_PRF", aesCmacPrfParameters);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        KeyManagerRegistry.globalInstance().registerKeyManager(b, z);
    }
}
