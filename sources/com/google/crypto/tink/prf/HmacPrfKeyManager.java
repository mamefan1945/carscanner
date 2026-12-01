package com.google.crypto.tink.prf;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableKeyDerivationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.prf.internal.HmacPrfProtoSerialization;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.gi0;
import defpackage.l4;
import defpackage.p5;
import defpackage.pq;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HmacPrfKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(2), HmacPrfKey.class, Prf.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.HmacPrfKey", Prf.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.HmacPrfKey.parser());
    public static final e4 c = new e4(15);
    public static final l4 d = new l4(7);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility e = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private HmacPrfKeyManager() {
    }

    public static final KeyTemplate hmacSha256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new gi0((byte) 2));
    }

    public static final KeyTemplate hmacSha512Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new gi0((byte) 3));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = e;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use HMAC in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        HmacPrfProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("HMAC_SHA256_PRF", PredefinedPrfParameters.HMAC_SHA256_PRF);
        map.put("HMAC_SHA512_PRF", PredefinedPrfParameters.HMAC_SHA512_PRF);
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(c, HmacPrfParameters.class);
        MutableKeyDerivationRegistry.globalInstance().add(d, HmacPrfParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(b, algorithmFipsCompatibility, z);
    }
}
