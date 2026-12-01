package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.StreamingAead;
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
import com.google.crypto.tink.streamingaead.internal.AesGcmHkdfStreamingProtoSerialization;
import defpackage.e4;
import defpackage.l4;
import defpackage.p5;
import defpackage.pq;
import defpackage.z4;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesGcmHkdfStreamingKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(21), AesGcmHkdfStreamingKey.class, StreamingAead.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create(StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL, StreamingAead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesGcmHkdfStreamingKey.parser());
    public static final e4 c = new e4(5);
    public static final l4 d = new l4(1);

    private AesGcmHkdfStreamingKeyManager() {
    }

    public static final KeyTemplate aes128GcmHkdf1MBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 9));
    }

    public static final KeyTemplate aes128GcmHkdf4KBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 10));
    }

    public static final KeyTemplate aes256GcmHkdf1MBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 7));
    }

    public static final KeyTemplate aes256GcmHkdf4KBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z4((byte) 8));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES-GCM HKDF Streaming AEAD is not supported in FIPS mode");
            return;
        }
        AesGcmHkdfStreamingProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("AES128_GCM_HKDF_4KB", PredefinedStreamingAeadParameters.AES128_GCM_HKDF_4KB);
        map.put("AES128_GCM_HKDF_1MB", PredefinedStreamingAeadParameters.AES128_GCM_HKDF_1MB);
        map.put("AES256_GCM_HKDF_4KB", PredefinedStreamingAeadParameters.AES256_GCM_HKDF_4KB);
        map.put("AES256_GCM_HKDF_1MB", PredefinedStreamingAeadParameters.AES256_GCM_HKDF_1MB);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyDerivationRegistry.globalInstance().add(d, AesGcmHkdfStreamingParameters.class);
        MutableKeyCreationRegistry.globalInstance().add(c, AesGcmHkdfStreamingParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        KeyManagerRegistry.globalInstance().registerKeyManager(b, z);
    }
}
