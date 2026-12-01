package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KmsAeadKey;
import defpackage.e4;
import defpackage.kq0;
import defpackage.p5;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class KmsAeadKeyManager {
    public static final PrimitiveConstructor a = PrimitiveConstructor.create(new kq0((byte) 3), LegacyKmsAeadKey.class, Aead.class);
    public static final KeyManager b = LegacyKeyManagerImpl.create(AeadConfig.KMS_AEAD_TYPE_URL, Aead.class, KeyData.KeyMaterialType.REMOTE, KmsAeadKey.parser());
    public static final e4 c = new e4((byte) 21);

    private KmsAeadKeyManager() {
    }

    public static KeyTemplate createKeyTemplate(String str) {
        try {
            return KeyTemplate.createFrom(LegacyKmsAeadParameters.create(str));
        } catch (GeneralSecurityException e) {
            throw new IllegalArgumentException(e);
        }
    }

    public static void register(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering KMS AEAD is not supported in FIPS mode");
            return;
        }
        ParametersSerializer parametersSerializer = a.a;
        MutableSerializationRegistry mutableSerializationRegistryGlobalInstance = MutableSerializationRegistry.globalInstance();
        mutableSerializationRegistryGlobalInstance.registerParametersSerializer(a.a);
        mutableSerializationRegistryGlobalInstance.registerParametersParser(a.b);
        mutableSerializationRegistryGlobalInstance.registerKeySerializer(a.c);
        mutableSerializationRegistryGlobalInstance.registerKeyParser(a.d);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(a);
        MutableKeyCreationRegistry.globalInstance().add(c, LegacyKmsAeadParameters.class);
        KeyManagerRegistry.globalInstance().registerKeyManager(b, z);
    }
}
