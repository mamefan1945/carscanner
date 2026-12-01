package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.aead.internal.AesGcmSivProtoSerialization;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableKeyDerivationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.l4;
import defpackage.p5;
import defpackage.pq;
import defpackage.z4;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmSivKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq((byte) 16), AesGcmSivKey.class, Aead.class);
    public static final e4 b = new e4((byte) 7);
    public static final l4 c = new l4((byte) 3);
    public static final KeyManager d = LegacyKeyManagerImpl.create(AeadConfig.AES_GCM_SIV_TYPE_URL, Aead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesGcmSivKey.parser());

    private AesGcmSivKeyManager() {
    }

    public static final KeyTemplate aes128GcmSivTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 25));
    }

    public static final KeyTemplate aes256GcmSivTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 26));
    }

    public static final KeyTemplate rawAes128GcmSivTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 24));
    }

    public static final KeyTemplate rawAes256GcmSivTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 27));
    }

    public static void register(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES GCM SIV is not supported in FIPS mode");
            return;
        }
        AesGcmSivProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        AesGcmSivParameters.Builder keySizeBytes = AesGcmSivParameters.builder().setKeySizeBytes(16);
        AesGcmSivParameters.Variant variant = AesGcmSivParameters.Variant.TINK;
        map.put("AES128_GCM_SIV", keySizeBytes.setVariant(variant).build());
        AesGcmSivParameters.Builder keySizeBytes2 = AesGcmSivParameters.builder().setKeySizeBytes(16);
        AesGcmSivParameters.Variant variant2 = AesGcmSivParameters.Variant.NO_PREFIX;
        map.put("AES128_GCM_SIV_RAW", keySizeBytes2.setVariant(variant2).build());
        map.put("AES256_GCM_SIV", AesGcmSivParameters.builder().setKeySizeBytes(32).setVariant(variant).build());
        map.put("AES256_GCM_SIV_RAW", AesGcmSivParameters.builder().setKeySizeBytes(32).setVariant(variant2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyDerivationRegistry.globalInstance().add(c, AesGcmSivParameters.class);
        MutableKeyCreationRegistry.globalInstance().add(b, AesGcmSivParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        KeyManagerRegistry.globalInstance().registerKeyManager(d, z);
    }
}
