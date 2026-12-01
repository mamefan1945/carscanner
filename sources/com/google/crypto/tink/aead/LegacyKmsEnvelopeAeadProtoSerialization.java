package com.google.crypto.tink.aead;

import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.KmsEnvelopeAeadKeyFormat;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.util.Bytes;
import defpackage.kq0;
import defpackage.my1;
import defpackage.nr0;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyKmsEnvelopeAeadProtoSerialization {
    public static final ParametersSerializer a;
    public static final ParametersParser b;
    public static final KeySerializer c;
    public static final KeyParser d;

    static {
        Bytes bytesFromPrintableAscii = Util.toBytesFromPrintableAscii(AeadConfig.KMS_ENVELOPE_AEAD_TYPE_URL);
        a = ParametersSerializer.create(new kq0((byte) 9), LegacyKmsEnvelopeAeadParameters.class, ProtoParametersSerialization.class);
        b = ParametersParser.create(new kq0((byte) 10), bytesFromPrintableAscii, ProtoParametersSerialization.class);
        c = KeySerializer.create(new kq0((byte) 11), LegacyKmsEnvelopeAeadKey.class, ProtoKeySerialization.class);
        d = KeyParser.create(new kq0((byte) 12), bytesFromPrintableAscii, ProtoKeySerialization.class);
    }

    private LegacyKmsEnvelopeAeadProtoSerialization() {
    }

    public static LegacyKmsEnvelopeAeadParameters a(KmsEnvelopeAeadKeyFormat kmsEnvelopeAeadKeyFormat, OutputPrefixType outputPrefixType) throws GeneralSecurityException {
        LegacyKmsEnvelopeAeadParameters.DekParsingStrategy dekParsingStrategy;
        LegacyKmsEnvelopeAeadParameters.Variant variant;
        Parameters parameters = TinkProtoParametersFormat.parse(KeyTemplate.newBuilder().setTypeUrl(kmsEnvelopeAeadKeyFormat.getDekTemplate().getTypeUrl()).setValue(kmsEnvelopeAeadKeyFormat.getDekTemplate().getValue()).setOutputPrefixType(OutputPrefixType.RAW).build().toByteArray());
        if (parameters instanceof AesGcmParameters) {
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_GCM;
        } else if (parameters instanceof ChaCha20Poly1305Parameters) {
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_CHACHA20POLY1305;
        } else if (parameters instanceof XChaCha20Poly1305Parameters) {
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_XCHACHA20POLY1305;
        } else if (parameters instanceof AesCtrHmacAeadParameters) {
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_CTR_HMAC;
        } else if (parameters instanceof AesEaxParameters) {
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_EAX;
        } else {
            if (!(parameters instanceof AesGcmSivParameters)) {
                my1.i(parameters, "Unsupported DEK parameters when parsing ");
                return null;
            }
            dekParsingStrategy = LegacyKmsEnvelopeAeadParameters.DekParsingStrategy.ASSUME_AES_GCM_SIV;
        }
        LegacyKmsEnvelopeAeadParameters.Builder builder = LegacyKmsEnvelopeAeadParameters.builder();
        int i = nr0.a[outputPrefixType.ordinal()];
        if (i == 1) {
            variant = LegacyKmsEnvelopeAeadParameters.Variant.TINK;
        } else {
            if (i != 2) {
                throw new GeneralSecurityException("Unable to parse OutputPrefixType: " + outputPrefixType.getNumber());
            }
            variant = LegacyKmsEnvelopeAeadParameters.Variant.NO_PREFIX;
        }
        return builder.setVariant(variant).setKekUri(kmsEnvelopeAeadKeyFormat.getKekUri()).setDekParametersForNewKeys((AeadParameters) parameters).setDekParsingStrategy(dekParsingStrategy).build();
    }

    public static KmsEnvelopeAeadKeyFormat b(LegacyKmsEnvelopeAeadParameters legacyKmsEnvelopeAeadParameters) throws GeneralSecurityException {
        try {
            return KmsEnvelopeAeadKeyFormat.newBuilder().setKekUri(legacyKmsEnvelopeAeadParameters.getKekUri()).setDekTemplate(KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(legacyKmsEnvelopeAeadParameters.getDekParametersForNewKeys()), ExtensionRegistryLite.getEmptyRegistry())).build();
        } catch (InvalidProtocolBufferException e) {
            kq0.m("Parsing KmsEnvelopeAeadKeyFormat failed: ", e);
            return null;
        }
    }

    public static OutputPrefixType c(LegacyKmsEnvelopeAeadParameters.Variant variant) throws GeneralSecurityException {
        if (LegacyKmsEnvelopeAeadParameters.Variant.TINK.equals(variant)) {
            return OutputPrefixType.TINK;
        }
        if (LegacyKmsEnvelopeAeadParameters.Variant.NO_PREFIX.equals(variant)) {
            return OutputPrefixType.RAW;
        }
        my1.i(variant, "Unable to serialize variant: ");
        return null;
    }

    public static void register(MutableSerializationRegistry mutableSerializationRegistry) {
        mutableSerializationRegistry.registerParametersSerializer(a);
        mutableSerializationRegistry.registerParametersParser(b);
        mutableSerializationRegistry.registerKeySerializer(c);
        mutableSerializationRegistry.registerKeyParser(d);
    }

    public static void register() {
        register(MutableSerializationRegistry.globalInstance());
    }
}
