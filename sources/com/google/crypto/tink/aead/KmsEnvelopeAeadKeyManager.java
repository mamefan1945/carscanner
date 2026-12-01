package com.google.crypto.tink.aead;

import com.google.crypto.tink.Aead;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.KeyTemplate;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyKeyManagerImpl;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.MutablePrimitiveRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KmsEnvelopeAeadKey;
import defpackage.e4;
import defpackage.kq0;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KmsEnvelopeAeadKeyManager {
    public static final KeyManager a = LegacyKeyManagerImpl.create(AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL, Aead.class, KeyData.KeyMaterialType.SYMMETRIC, KmsEnvelopeAeadKey.parser());
    public static final e4 b = new e4((byte) 22);
    public static final PrimitiveConstructor c = PrimitiveConstructor.create(new kq0((byte) 4), LegacyKmsEnvelopeAeadKey.class, Aead.class);

    private KmsEnvelopeAeadKeyManager() {
    }

    public static AeadParameters a(Parameters parameters) {
        if (parameters instanceof AesGcmParameters) {
            AesGcmParameters aesGcmParameters = (AesGcmParameters) parameters;
            return AesGcmParameters.builder().setIvSizeBytes(aesGcmParameters.getIvSizeBytes()).setKeySizeBytes(aesGcmParameters.getKeySizeBytes()).setTagSizeBytes(aesGcmParameters.getTagSizeBytes()).setVariant(AesGcmParameters.Variant.NO_PREFIX).build();
        }
        if (parameters instanceof ChaCha20Poly1305Parameters) {
            return ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.NO_PREFIX);
        }
        if (parameters instanceof XChaCha20Poly1305Parameters) {
            return XChaCha20Poly1305Parameters.create(XChaCha20Poly1305Parameters.Variant.NO_PREFIX);
        }
        if (parameters instanceof AesCtrHmacAeadParameters) {
            AesCtrHmacAeadParameters aesCtrHmacAeadParameters = (AesCtrHmacAeadParameters) parameters;
            return AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(aesCtrHmacAeadParameters.getAesKeySizeBytes()).setHmacKeySizeBytes(aesCtrHmacAeadParameters.getHmacKeySizeBytes()).setTagSizeBytes(aesCtrHmacAeadParameters.getTagSizeBytes()).setIvSizeBytes(aesCtrHmacAeadParameters.getIvSizeBytes()).setHashType(aesCtrHmacAeadParameters.getHashType()).setVariant(AesCtrHmacAeadParameters.Variant.NO_PREFIX).build();
        }
        if (parameters instanceof AesEaxParameters) {
            AesEaxParameters aesEaxParameters = (AesEaxParameters) parameters;
            return AesEaxParameters.builder().setIvSizeBytes(aesEaxParameters.getIvSizeBytes()).setKeySizeBytes(aesEaxParameters.getKeySizeBytes()).setTagSizeBytes(aesEaxParameters.getTagSizeBytes()).setVariant(AesEaxParameters.Variant.NO_PREFIX).build();
        }
        if (parameters instanceof AesGcmSivParameters) {
            return AesGcmSivParameters.builder().setKeySizeBytes(((AesGcmSivParameters) parameters).getKeySizeBytes()).setVariant(AesGcmSivParameters.Variant.NO_PREFIX).build();
        }
        v20.k(parameters, "Illegal parameters");
        return null;
    }

    public static KeyTemplate createKeyTemplate(String str, KeyTemplate keyTemplate) {
        LegacyKmsEnvelopeAeadParameters.DekParsingStrategy dekParsingStrategy;
        try {
            AeadParameters aeadParametersA = a(keyTemplate.toParameters());
            LegacyKmsEnvelopeAeadParameters.Builder kekUri = LegacyKmsEnvelopeAeadParameters.builder().setKekUri(str);
            if (aeadParametersA instanceof AesGcmParameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_GCM;
            } else if (aeadParametersA instanceof ChaCha20Poly1305Parameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_CHACHA20POLY1305;
            } else if (aeadParametersA instanceof XChaCha20Poly1305Parameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_XCHACHA20POLY1305;
            } else if (aeadParametersA instanceof AesCtrHmacAeadParameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_CTR_HMAC;
            } else if (aeadParametersA instanceof AesEaxParameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_EAX;
            } else if (aeadParametersA instanceof AesGcmSivParameters) {
                dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_GCM_SIV;
            } else {
                v20.k(aeadParametersA, "Illegal parameters");
                dekParsingStrategy = null;
            }
            return KeyTemplate.createFrom(kekUri.setDekParsingStrategy(dekParsingStrategy).setDekParametersForNewKeys(aeadParametersA).build());
        } catch (GeneralSecurityException e) {
            v20.l("Cannot create LegacyKmsEnvelopeAeadParameters for template: ", keyTemplate, e);
            return null;
        }
    }

    public static void register(boolean z) {
        if (!TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_NOT_FIPS.isCompatible()) {
            p5.j("Registering KMS Envelope AEAD is not supported in FIPS mode");
            return;
        }
        LegacyKmsEnvelopeAeadProtoSerialization.register();
        MutableKeyCreationRegistry.globalInstance().add(b, LegacyKmsEnvelopeAeadParameters.class);
        MutablePrimitiveRegistry.globalInstance().registerPrimitiveConstructor(c);
        KeyManagerRegistry.globalInstance().registerKeyManager(a, z);
    }
}
