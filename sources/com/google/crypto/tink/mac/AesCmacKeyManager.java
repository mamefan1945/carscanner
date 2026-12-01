package com.google.crypto.tink.mac;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.Mac;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.internal.AesCmacProtoSerialization;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.p5;
import defpackage.z3;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacKeyManager {
    public static final e4 a = new e4(0);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new z3(1), AesCmacKey.class, ChunkedMac.class);
    public static final PrimitiveConstructor c = PrimitiveConstructor.create(new z3(2), AesCmacKey.class, Mac.class);
    public static final KeyManager d = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.AesCmacKey", Mac.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesCmacKey.parser());

    private AesCmacKeyManager() {
    }

    public static final KeyTemplate aes256CmacTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 3));
    }

    public static final KeyTemplate rawAes256CmacTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 4));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES CMAC is not supported in FIPS mode");
            return;
        }
        AesCmacProtoSerialization.register();
        MutableKeyCreationRegistry.globalInstance().add(a, AesCmacParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(c);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        AesCmacParameters aesCmacParameters = PredefinedMacParameters.AES_CMAC;
        map.put("AES_CMAC", aesCmacParameters);
        map.put("AES256_CMAC", aesCmacParameters);
        map.put("AES256_CMAC_RAW", AesCmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesCmacParameters.Variant.NO_PREFIX).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        KeyManagerRegistry.globalInstance().registerKeyManager(d, z);
    }
}
