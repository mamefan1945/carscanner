package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.aead.internal.ChaCha20Poly1305ProtoSerialization;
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
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ChaCha20Poly1305KeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new p5((byte) 20), ChaCha20Poly1305Key.class, Aead.class);
    public static final e4 b = new e4((byte) 9);
    public static final KeyManager c = LegacyKeyManagerImpl.create(AeadConfig.CHACHA20_POLY1305_TYPE_URL, Aead.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.ChaCha20Poly1305Key.parser());

    private ChaCha20Poly1305KeyManager() {
    }

    public static final KeyTemplate chaCha20Poly1305Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new p5((byte) 19));
    }

    public static final KeyTemplate rawChaCha20Poly1305Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new p5((byte) 18));
    }

    public static void register(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering ChaCha20Poly1305 is not supported in FIPS mode");
            return;
        }
        ChaCha20Poly1305ProtoSerialization.register();
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableKeyCreationRegistry.globalInstance().add(b, ChaCha20Poly1305Parameters.class);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        map.put("CHACHA20_POLY1305", ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.TINK));
        map.put("CHACHA20_POLY1305_RAW", ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.NO_PREFIX));
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        KeyManagerRegistry.globalInstance().registerKeyManager(c, z);
    }
}
