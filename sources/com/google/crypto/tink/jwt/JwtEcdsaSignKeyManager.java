package com.google.crypto.tink.jwt;

import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutableParametersRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.KeyData;
import defpackage.e4;
import defpackage.p5;
import defpackage.qo0;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtEcdsaSignKeyManager {
    public static final PrivateKeyManager a = LegacyKeyManagerImpl.createPrivateKeyManager("type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey", Void.class, com.google.crypto.tink.proto.JwtEcdsaPrivateKey.parser());
    public static final KeyManager b;
    public static final PrimitiveConstructor c;
    public static final e4 d;
    public static final TinkFipsUtil.AlgorithmFipsCompatibility e;

    static {
        PrimitiveConstructor primitiveConstructor = c.a;
        b = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.JwtEcdsaPublicKey", Void.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.JwtEcdsaPublicKey.parser());
        c = PrimitiveConstructor.create(new qo0((byte) 4), JwtEcdsaPrivateKey.class, JwtPublicKeySign.class);
        d = new e4((byte) 17);
        e = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    }

    private JwtEcdsaSignKeyManager() {
    }

    public static void registerPair(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = e;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use ECDSA in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(a, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(b, algorithmFipsCompatibility, false);
        MutableKeyCreationRegistry.globalInstance().add(d, JwtEcdsaParameters.class);
        ParametersSerializer parametersSerializer = a.a;
        MutableSerializationRegistry mutableSerializationRegistryGlobalInstance = MutableSerializationRegistry.globalInstance();
        mutableSerializationRegistryGlobalInstance.registerParametersSerializer(a.a);
        mutableSerializationRegistryGlobalInstance.registerParametersParser(a.b);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(a.c);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(a.d);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(a.e);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(a.f);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(c.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(c);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        JwtEcdsaParameters.Builder builder = JwtEcdsaParameters.builder();
        JwtEcdsaParameters.Algorithm algorithm = JwtEcdsaParameters.Algorithm.ES256;
        JwtEcdsaParameters.Builder algorithm2 = builder.setAlgorithm(algorithm);
        JwtEcdsaParameters.KidStrategy kidStrategy = JwtEcdsaParameters.KidStrategy.IGNORED;
        map.put("JWT_ES256_RAW", algorithm2.setKidStrategy(kidStrategy).build());
        JwtEcdsaParameters.Builder algorithm3 = JwtEcdsaParameters.builder().setAlgorithm(algorithm);
        JwtEcdsaParameters.KidStrategy kidStrategy2 = JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID;
        map.put("JWT_ES256", algorithm3.setKidStrategy(kidStrategy2).build());
        JwtEcdsaParameters.Builder builder2 = JwtEcdsaParameters.builder();
        JwtEcdsaParameters.Algorithm algorithm4 = JwtEcdsaParameters.Algorithm.ES384;
        map.put("JWT_ES384_RAW", builder2.setAlgorithm(algorithm4).setKidStrategy(kidStrategy).build());
        map.put("JWT_ES384", JwtEcdsaParameters.builder().setAlgorithm(algorithm4).setKidStrategy(kidStrategy2).build());
        JwtEcdsaParameters.Builder builder3 = JwtEcdsaParameters.builder();
        JwtEcdsaParameters.Algorithm algorithm5 = JwtEcdsaParameters.Algorithm.ES512;
        map.put("JWT_ES512_RAW", builder3.setAlgorithm(algorithm5).setKidStrategy(kidStrategy).build());
        map.put("JWT_ES512", JwtEcdsaParameters.builder().setAlgorithm(algorithm5).setKidStrategy(kidStrategy2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
    }
}
