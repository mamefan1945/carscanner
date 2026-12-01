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
import com.google.crypto.tink.prf.internal.HkdfPrfProtoSerialization;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.subtle.prf.StreamingPrf;
import defpackage.e4;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class HkdfPrfKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new v20(22), HkdfPrfKey.class, StreamingPrf.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new v20(23), HkdfPrfKey.class, Prf.class);
    public static final KeyManager c = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.HkdfPrfKey", Prf.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.HkdfPrfKey.parser());
    public static final e4 d = new e4(13);

    private HkdfPrfKeyManager() {
    }

    public static void a(HkdfPrfParameters hkdfPrfParameters) {
        if (hkdfPrfParameters.getKeySizeBytes() < 32) {
            p5.j("Key size must be at least 32");
        } else {
            if (hkdfPrfParameters.getHashType() == HkdfPrfParameters.HashType.SHA256 || hkdfPrfParameters.getHashType() == HkdfPrfParameters.HashType.SHA512) {
                return;
            }
            p5.j("Hash type must be SHA256 or SHA512");
        }
    }

    public static final KeyTemplate hkdfSha256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new v20((byte) 21));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering HKDF PRF is not supported in FIPS mode");
            return;
        }
        HkdfPrfProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableKeyCreationRegistry.globalInstance().add(d, HkdfPrfParameters.class);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("HKDF_SHA256", PredefinedPrfParameters.HKDF_SHA256);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        KeyManagerRegistry.globalInstance().registerKeyManager(c, z);
    }

    public static String staticKeyType() {
        return "type.googleapis.com/google.crypto.tink.HkdfPrfKey";
    }
}
