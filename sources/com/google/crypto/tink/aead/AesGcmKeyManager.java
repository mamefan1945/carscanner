package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.aead.internal.AesGcmProtoSerialization;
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
public final class AesGcmKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq((byte) 1), AesGcmKey.class, Aead.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create(AeadConfig.AES_GCM_TYPE_URL, Aead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesGcmKey.parser());
    public static final l4 c = new l4(2);
    public static final e4 d = new e4((byte) 6);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility e = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private AesGcmKeyManager() {
    }

    public static final KeyTemplate aes128GcmTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 16));
    }

    public static final KeyTemplate aes256GcmTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 18));
    }

    public static final KeyTemplate rawAes128GcmTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 17));
    }

    public static final KeyTemplate rawAes256GcmTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 15));
    }

    public static void register(boolean z) {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = e;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use AES-GCM in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        AesGcmProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("AES128_GCM", PredefinedAeadParameters.AES128_GCM);
        AesGcmParameters.Builder tagSizeBytes = AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16);
        AesGcmParameters.Variant variant = AesGcmParameters.Variant.NO_PREFIX;
        map.put("AES128_GCM_RAW", tagSizeBytes.setVariant(variant).build());
        map.put("AES256_GCM", PredefinedAeadParameters.AES256_GCM);
        map.put("AES256_GCM_RAW", AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(variant).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyDerivationRegistry.globalInstance().add(c, AesGcmParameters.class);
        MutableKeyCreationRegistry.globalInstance().add(d, AesGcmParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(b, algorithmFipsCompatibility, z);
    }
}
