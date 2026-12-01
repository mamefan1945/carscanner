package com.google.crypto.tink.signature;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.PublicKeyVerify;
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
import com.google.crypto.tink.signature.internal.Ed25519ProtoSerialization;
import defpackage.e4;
import defpackage.l4;
import defpackage.p5;
import defpackage.pq;
import defpackage.v20;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Ed25519PrivateKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new pq(8), Ed25519PrivateKey.class, PublicKeySign.class);
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new pq(9), Ed25519PublicKey.class, PublicKeyVerify.class);
    public static final PrivateKeyManager c = LegacyKeyManagerImpl.createPrivateKeyManager(SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL, PublicKeySign.class, com.google.crypto.tink.proto.Ed25519PrivateKey.parser());
    public static final KeyManager d = LegacyKeyManagerImpl.create(SignatureConfig.ED25519_PUBLIC_KEY_TYPE_URL, PublicKeyVerify.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.Ed25519PublicKey.parser());
    public static final l4 e = new l4(5);
    public static final e4 f = new e4(12);

    private Ed25519PrivateKeyManager() {
    }

    public static final KeyTemplate ed25519Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new v20((byte) 7));
    }

    public static final KeyTemplate rawEd25519Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new v20((byte) 6));
    }

    public static void registerPair(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering AES GCM SIV is not supported in FIPS mode");
            return;
        }
        Ed25519ProtoSerialization.register();
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("ED25519", Ed25519Parameters.create(Ed25519Parameters.Variant.TINK));
        Ed25519Parameters.Variant variant = Ed25519Parameters.Variant.NO_PREFIX;
        map.put("ED25519_RAW", Ed25519Parameters.create(variant));
        map.put("ED25519WithRawOutput", Ed25519Parameters.create(variant));
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(f, Ed25519Parameters.class);
        MutableKeyDerivationRegistry.globalInstance().add(e, Ed25519Parameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        KeyManagerRegistry.globalInstance().registerKeyManager(c, z);
        KeyManagerRegistry.globalInstance().registerKeyManager(d, false);
    }
}
