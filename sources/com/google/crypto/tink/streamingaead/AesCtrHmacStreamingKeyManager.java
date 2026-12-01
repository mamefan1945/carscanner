package com.google.crypto.tink.streamingaead;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.StreamingAead;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.streamingaead.internal.AesCtrHmacStreamingProtoSerialization;
import defpackage.e4;
import defpackage.p5;
import defpackage.pq;
import defpackage.z3;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCtrHmacStreamingKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(20), AesCtrHmacStreamingKey.class, StreamingAead.class);
    public static final e4 b = new e4(3);
    public static final KeyManager c = LegacyKeyManagerImpl.create(StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL, StreamingAead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.AesCtrHmacStreamingKey.parser());

    private AesCtrHmacStreamingKeyManager() {
    }

    public static final KeyTemplate aes128CtrHmacSha2561MBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 23));
    }

    public static final KeyTemplate aes128CtrHmacSha2564KBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 22));
    }

    public static final KeyTemplate aes256CtrHmacSha2561MBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 24));
    }

    public static final KeyTemplate aes256CtrHmacSha2564KBTemplate() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new z3((byte) 21));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES CTR HMAC Streaming AEAD is not supported in FIPS mode");
            return;
        }
        AesCtrHmacStreamingProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("AES128_CTR_HMAC_SHA256_4KB", PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB);
        map.put("AES128_CTR_HMAC_SHA256_1MB", PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_1MB);
        map.put("AES256_CTR_HMAC_SHA256_4KB", PredefinedStreamingAeadParameters.AES256_CTR_HMAC_SHA256_4KB);
        map.put("AES256_CTR_HMAC_SHA256_1MB", PredefinedStreamingAeadParameters.AES256_CTR_HMAC_SHA256_1MB);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(b, AesCtrHmacStreamingParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        KeyManagerRegistry.globalInstance().registerKeyManager(c, z);
    }
}
