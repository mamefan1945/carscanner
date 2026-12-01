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
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JwtRsaSsaPkcs1SignKeyManager {
    public static final PrivateKeyManager a = LegacyKeyManagerImpl.createPrivateKeyManager("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey", Void.class, com.google.crypto.tink.proto.JwtRsaSsaPkcs1PrivateKey.parser());
    public static final KeyManager b;
    public static final PrimitiveConstructor c;
    public static final e4 d;
    public static final TinkFipsUtil.AlgorithmFipsCompatibility e;

    static {
        PrimitiveConstructor primitiveConstructor = h.a;
        b = LegacyKeyManagerImpl.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PublicKey", Void.class, KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey.parser());
        c = PrimitiveConstructor.create(new qo0((byte) 20), JwtRsaSsaPkcs1PrivateKey.class, JwtPublicKeySign.class);
        d = new e4((byte) 19);
        e = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    }

    private JwtRsaSsaPkcs1SignKeyManager() {
    }

    public static void registerPair(boolean z) throws GeneralSecurityException {
        TinkFipsUtil.AlgorithmFipsCompatibility algorithmFipsCompatibility = e;
        if (!algorithmFipsCompatibility.isCompatible()) {
            p5.j("Can not use RSA SSA PKCS1 in FIPS-mode, as BoringCrypto module is not available.");
            return;
        }
        ParametersSerializer parametersSerializer = f.a;
        MutableSerializationRegistry mutableSerializationRegistryGlobalInstance = MutableSerializationRegistry.globalInstance();
        mutableSerializationRegistryGlobalInstance.registerParametersSerializer(f.a);
        mutableSerializationRegistryGlobalInstance.registerParametersParser(f.b);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(f.c);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(f.d);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(f.e);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(f.f);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(h.a);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(c);
        MutableParametersRegistry mutableParametersRegistryGlobalInstance = MutableParametersRegistry.globalInstance();
        HashMap map = new HashMap();
        JwtRsaSsaPkcs1Parameters.Builder modulusSizeBits = JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(2048);
        BigInteger bigInteger = JwtRsaSsaPkcs1Parameters.F4;
        JwtRsaSsaPkcs1Parameters.Builder publicExponent = modulusSizeBits.setPublicExponent(bigInteger);
        JwtRsaSsaPkcs1Parameters.Algorithm algorithm = JwtRsaSsaPkcs1Parameters.Algorithm.RS256;
        JwtRsaSsaPkcs1Parameters.Builder algorithm2 = publicExponent.setAlgorithm(algorithm);
        JwtRsaSsaPkcs1Parameters.KidStrategy kidStrategy = JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED;
        map.put("JWT_RS256_2048_F4_RAW", algorithm2.setKidStrategy(kidStrategy).build());
        JwtRsaSsaPkcs1Parameters.Builder algorithm3 = JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(2048).setPublicExponent(bigInteger).setAlgorithm(algorithm);
        JwtRsaSsaPkcs1Parameters.KidStrategy kidStrategy2 = JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID;
        map.put("JWT_RS256_2048_F4", algorithm3.setKidStrategy(kidStrategy2).build());
        map.put("JWT_RS256_3072_F4_RAW", JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm).setKidStrategy(kidStrategy).build());
        map.put("JWT_RS256_3072_F4", JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm).setKidStrategy(kidStrategy2).build());
        JwtRsaSsaPkcs1Parameters.Builder publicExponent2 = JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger);
        JwtRsaSsaPkcs1Parameters.Algorithm algorithm4 = JwtRsaSsaPkcs1Parameters.Algorithm.RS384;
        map.put("JWT_RS384_3072_F4_RAW", publicExponent2.setAlgorithm(algorithm4).setKidStrategy(kidStrategy).build());
        map.put("JWT_RS384_3072_F4", JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(bigInteger).setAlgorithm(algorithm4).setKidStrategy(kidStrategy2).build());
        JwtRsaSsaPkcs1Parameters.Builder publicExponent3 = JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(4096).setPublicExponent(bigInteger);
        JwtRsaSsaPkcs1Parameters.Algorithm algorithm5 = JwtRsaSsaPkcs1Parameters.Algorithm.RS512;
        map.put("JWT_RS512_4096_F4_RAW", publicExponent3.setAlgorithm(algorithm5).setKidStrategy(kidStrategy).build());
        map.put("JWT_RS512_4096_F4", JwtRsaSsaPkcs1Parameters.builder().setModulusSizeBits(4096).setPublicExponent(bigInteger).setAlgorithm(algorithm5).setKidStrategy(kidStrategy2).build());
        mutableParametersRegistryGlobalInstance.putAll(Collections.unmodifiableMap(map));
        MutableKeyCreationRegistry.globalInstance().add(d, JwtRsaSsaPkcs1Parameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(a, algorithmFipsCompatibility, z);
        KeyManagerRegistry.globalInstance().registerKeyManagerWithFipsCompatibility(b, algorithmFipsCompatibility, false);
    }
}
