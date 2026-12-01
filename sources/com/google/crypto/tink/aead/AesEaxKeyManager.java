package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.aead.internal.AesEaxProtoSerialization;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.p5;
import defpackage.pq;
import defpackage.z3;
import defpackage.z4;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesEaxKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq((byte) 15), AesEaxKey.class, Aead.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create(AeadConfig.AES_EAX_TYPE_URL, Aead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesEaxKey.parser());
    public static final e4 c = new e4((byte) 4);

    private AesEaxKeyManager() {
    }

    public static final KeyTemplate aes128EaxTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 29));
    }

    public static final KeyTemplate aes256EaxTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 1));
    }

    public static final KeyTemplate rawAes128EaxTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 0));
    }

    public static final KeyTemplate rawAes256EaxTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 2));
    }

    public static void register(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES EAX is not supported in FIPS mode");
            return;
        }
        AesEaxProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("AES128_EAX", PredefinedAeadParameters.AES128_EAX);
        AesEaxParameters.Builder tagSizeBytes = AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(16).setTagSizeBytes(16);
        AesEaxParameters.Variant variant = AesEaxParameters.Variant.NO_PREFIX;
        map.put("AES128_EAX_RAW", tagSizeBytes.setVariant(variant).build());
        map.put("AES256_EAX", PredefinedAeadParameters.AES256_EAX);
        map.put("AES256_EAX_RAW", AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(variant).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(c, AesEaxParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManager(b, z);
    }
}
