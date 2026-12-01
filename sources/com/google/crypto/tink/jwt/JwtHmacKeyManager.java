package com.google.crypto.tink.jwt;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.KeyData;
import defpackage.b2;
import defpackage.e4;
import defpackage.p5;
import defpackage.qo0;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtHmacKeyManager {
    public static final KeyManager a = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.JwtHmacKey", Void.class, KeyData.KeyMaterialType.SYMMETRIC, com.google.crypto.tink.proto.JwtHmacKey.parser());
    public static final PrimitiveConstructor b = PrimitiveConstructor.create(new qo0(9), JwtHmacKey.class, JwtMac.class);
    public static final e4 c = new e4(18);
    public static final TinkFipsUtil.AlgorithmFipsCompatibility d = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;

    private JwtHmacKeyManager() {
    }

    public static void a(JwtHmacParameters jwtHmacParameters) {
        int i = jwtHmacParameters.getAlgorithm().equals(JwtHmacParameters.Algorithm.HS256) ? 32 : Integer.MAX_VALUE;
        if (jwtHmacParameters.getAlgorithm().equals(JwtHmacParameters.Algorithm.HS384)) {
            i = 48;
        }
        if (jwtHmacParameters.getAlgorithm().equals(JwtHmacParameters.Algorithm.HS512)) {
            i = 64;
        }
        if (jwtHmacParameters.getKeySizeBytes() < i) {
            throw new GeneralSecurityException(b2.j(i, "Key size must be at least "));
        }
    }

    public static final KeyTemplate hs256Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new qo0((byte) 7));
    }

    public static final KeyTemplate hs384Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new qo0((byte) 6));
    }

    public static final KeyTemplate hs512Template() {
        return (KeyTemplate) TinkBugException.exceptionIsBug(new qo0((byte) 8));
    }

    public static void register(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = d;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use HMAC in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        ParametersSerializer parametersSerializer = e.a;
        MutableSerializationRegistry mutableSerializationRegistryGlobalInstance = MutableSerializationRegistry.globalInstance();
        mutableSerializationRegistryGlobalInstance.registerParametersSerializer(e.a);
        mutableSerializationRegistryGlobalInstance.registerParametersParser(e.b);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(e.c);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(e.d);
        MutableKeyCreationRegistry.globalInstance().add(c, JwtHmacParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(b);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        JwtHmacParameters.Builder keySizeBytes = JwtHmacParameters.builder().setKeySizeBytes(32);
        JwtHmacParameters.Algorithm algorithm = JwtHmacParameters.Algorithm.HS256;
        JwtHmacParameters.Builder algorithm2 = keySizeBytes.setAlgorithm(algorithm);
        JwtHmacParameters.KidStrategy kidStrategy = JwtHmacParameters.KidStrategy.IGNORED;
        map.put("JWT_HS256_RAW", algorithm2.setKidStrategy(kidStrategy).build());
        JwtHmacParameters.Builder algorithm3 = JwtHmacParameters.builder().setKeySizeBytes(32).setAlgorithm(algorithm);
        JwtHmacParameters.KidStrategy kidStrategy2 = JwtHmacParameters.KidStrategy.BASE64_ENCODED_KEY_ID;
        map.put("JWT_HS256", algorithm3.setKidStrategy(kidStrategy2).build());
        JwtHmacParameters.Builder keySizeBytes2 = JwtHmacParameters.builder().setKeySizeBytes(48);
        JwtHmacParameters.Algorithm algorithm4 = JwtHmacParameters.Algorithm.HS384;
        map.put("JWT_HS384_RAW", keySizeBytes2.setAlgorithm(algorithm4).setKidStrategy(kidStrategy).build());
        map.put("JWT_HS384", JwtHmacParameters.builder().setKeySizeBytes(48).setAlgorithm(algorithm4).setKidStrategy(kidStrategy2).build());
        JwtHmacParameters.Builder keySizeBytes3 = JwtHmacParameters.builder().setKeySizeBytes(64);
        JwtHmacParameters.Algorithm algorithm5 = JwtHmacParameters.Algorithm.HS512;
        map.put("JWT_HS512_RAW", keySizeBytes3.setAlgorithm(algorithm5).setKidStrategy(kidStrategy).build());
        map.put("JWT_HS512", JwtHmacParameters.builder().setKeySizeBytes(64).setAlgorithm(algorithm5).setKidStrategy(kidStrategy2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(a, algorithmFipsCompatibility, z);
    }

    public TinkFipsUtil.AlgorithmFipsCompatibility fipsStatus() {
        return d;
    }
}
