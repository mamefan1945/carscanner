package defpackage;

import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.AesEaxKey;
import com.google.crypto.tink.aead.AesEaxKeyManager;
import com.google.crypto.tink.aead.AesEaxParameters;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.AesGcmKeyManager;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.AesGcmSivKeyManager;
import com.google.crypto.tink.aead.AesGcmSivParameters;
import com.google.crypto.tink.aead.internal.AesEaxProtoSerialization;
import com.google.crypto.tink.aead.internal.AesGcmProtoSerialization;
import com.google.crypto.tink.aead.internal.AesGcmSiv;
import com.google.crypto.tink.aead.internal.AesGcmSivProtoSerialization;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.AesEaxKeyFormat;
import com.google.crypto.tink.proto.AesGcmHkdfStreamingKeyFormat;
import com.google.crypto.tink.proto.AesGcmKeyFormat;
import com.google.crypto.tink.proto.AesGcmSivKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKeyManager;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import com.google.crypto.tink.streamingaead.StreamingAeadConfig;
import com.google.crypto.tink.streamingaead.internal.AesGcmHkdfStreamingProtoSerialization;
import com.google.crypto.tink.util.SecretBytes;
import java.security.GeneralSecurityException;
import javax.crypto.Cipher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class z4 implements TinkBugException.ThrowingSupplier, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, AesGcmSiv.ThrowingSupplier {
    public final /* synthetic */ byte a;

    public /* synthetic */ z4(byte b) {
        this.a = b;
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 5:
                AesEaxKey aesEaxKey = (AesEaxKey) key;
                ParametersSerializer parametersSerializer = AesEaxProtoSerialization.a;
                return ProtoKeySerialization.create(AeadConfig.AES_EAX_TYPE_URL, com.google.crypto.tink.proto.AesEaxKey.newBuilder().setParams(AesEaxProtoSerialization.a(aesEaxKey.getParameters())).setKeyValue(ByteString.copyFrom(aesEaxKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesEaxProtoSerialization.b(aesEaxKey.getParameters().getVariant()), aesEaxKey.getIdRequirementOrNull());
            case 13:
                AesGcmHkdfStreamingKey aesGcmHkdfStreamingKey = (AesGcmHkdfStreamingKey) key;
                ParametersSerializer parametersSerializer2 = AesGcmHkdfStreamingProtoSerialization.a;
                return ProtoKeySerialization.create(StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL, com.google.crypto.tink.proto.AesGcmHkdfStreamingKey.newBuilder().setKeyValue(ByteString.copyFrom(aesGcmHkdfStreamingKey.getInitialKeyMaterial().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).setParams(AesGcmHkdfStreamingProtoSerialization.b(aesGcmHkdfStreamingKey.getParameters())).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, aesGcmHkdfStreamingKey.getIdRequirementOrNull());
            default:
                AesGcmKey aesGcmKey = (AesGcmKey) key;
                ParametersSerializer parametersSerializer3 = AesGcmProtoSerialization.a;
                AesGcmProtoSerialization.c(aesGcmKey.getParameters());
                return ProtoKeySerialization.create(AeadConfig.AES_GCM_TYPE_URL, com.google.crypto.tink.proto.AesGcmKey.newBuilder().setKeyValue(ByteString.copyFrom(aesGcmKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesGcmProtoSerialization.a(aesGcmKey.getParameters().getVariant()), aesGcmKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 4:
                ParametersSerializer parametersSerializer = AesEaxProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.AES_EAX_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesEaxProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesEaxKeyFormat from = AesEaxKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    return AesEaxParameters.builder().setKeySizeBytes(from.getKeySize()).setIvSizeBytes(from.getParams().getIvSize()).setTagSizeBytes(16).setVariant(AesEaxProtoSerialization.c(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing AesEaxParameters failed: ", e);
                    return null;
                }
            case 12:
                ParametersSerializer parametersSerializer2 = AesGcmHkdfStreamingProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesGcmHkdfStreamingParameters.parseParameters: ")));
                    return null;
                }
                try {
                    AesGcmHkdfStreamingKeyFormat from2 = AesGcmHkdfStreamingKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() == 0) {
                        return AesGcmHkdfStreamingProtoSerialization.a(from2.getParams(), from2.getKeySize());
                    }
                    p5.j("Only version 0 parameters are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing AesGcmHkdfStreamingParameters failed: ", e2);
                    return null;
                }
            case 20:
                ParametersSerializer parametersSerializer3 = AesGcmProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.AES_GCM_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesGcmProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesGcmKeyFormat from3 = AesGcmKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() == 0) {
                        return AesGcmParameters.builder().setKeySizeBytes(from3.getKeySize()).setIvSizeBytes(12).setTagSizeBytes(16).setVariant(AesGcmProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                    }
                    p5.j("Only version 0 parameters are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e3) {
                    kq0.m("Parsing AesGcmParameters failed: ", e3);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer4 = AesGcmSivProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.AES_GCM_SIV_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesGcmSivProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesGcmSivKeyFormat from4 = AesGcmSivKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from4.getVersion() == 0) {
                        return AesGcmSivParameters.builder().setKeySizeBytes(from4.getKeySize()).setVariant(AesGcmSivProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                    }
                    p5.j("Only version 0 parameters are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e4) {
                    kq0.m("Parsing AesGcmSivParameters failed: ", e4);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 3:
                AesEaxParameters aesEaxParameters = (AesEaxParameters) parameters;
                ParametersSerializer parametersSerializer = AesEaxProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.AES_EAX_TYPE_URL).setValue(AesEaxKeyFormat.newBuilder().setParams(AesEaxProtoSerialization.a(aesEaxParameters)).setKeySize(aesEaxParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(AesEaxProtoSerialization.b(aesEaxParameters.getVariant())).build());
            case 11:
                AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters = (AesGcmHkdfStreamingParameters) parameters;
                ParametersSerializer parametersSerializer2 = AesGcmHkdfStreamingProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL).setValue(AesGcmHkdfStreamingKeyFormat.newBuilder().setKeySize(aesGcmHkdfStreamingParameters.getKeySizeBytes()).setParams(AesGcmHkdfStreamingProtoSerialization.b(aesGcmHkdfStreamingParameters)).build().toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build());
            case 19:
                AesGcmParameters aesGcmParameters = (AesGcmParameters) parameters;
                AesGcmProtoSerialization.c(aesGcmParameters);
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.AES_GCM_TYPE_URL).setValue(AesGcmKeyFormat.newBuilder().setKeySize(aesGcmParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(AesGcmProtoSerialization.a(aesGcmParameters.getVariant())).build());
            default:
                AesGcmSivParameters aesGcmSivParameters = (AesGcmSivParameters) parameters;
                ParametersSerializer parametersSerializer3 = AesGcmSivProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.AES_GCM_SIV_TYPE_URL).setValue(AesGcmSivKeyFormat.newBuilder().setKeySize(aesGcmSivParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(AesGcmSivProtoSerialization.a(aesGcmSivParameters.getVariant())).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 6:
                ParametersSerializer parametersSerializer = AesEaxProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.AES_EAX_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesEaxProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesEaxKey from = com.google.crypto.tink.proto.AesEaxKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return AesEaxKey.builder().setParameters(AesEaxParameters.builder().setKeySizeBytes(from.getKeyValue().size()).setIvSizeBytes(from.getParams().getIvSize()).setTagSizeBytes(16).setVariant(AesEaxProtoSerialization.c(protoKeySerialization.getOutputPrefixType())).build()).setKeyBytes(SecretBytes.copyFrom(from.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException unused) {
                    p5.j("Parsing AesEaxcKey failed");
                    return null;
                }
            case 14:
                ParametersSerializer parametersSerializer2 = AesGcmHkdfStreamingProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(StreamingAeadConfig.AES_GCM_HKDF_STREAMINGAEAD_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesGcmHkdfStreamingParameters.parseParameters");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesGcmHkdfStreamingKey from2 = com.google.crypto.tink.proto.AesGcmHkdfStreamingKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() == 0) {
                        return AesGcmHkdfStreamingKey.create(AesGcmHkdfStreamingProtoSerialization.a(from2.getParams(), from2.getKeyValue().size()), SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)));
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused2) {
                    p5.j("Parsing AesGcmHkdfStreamingKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer3 = AesGcmProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.AES_GCM_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesGcmProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesGcmKey from3 = com.google.crypto.tink.proto.AesGcmKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return AesGcmKey.builder().setParameters(AesGcmParameters.builder().setKeySizeBytes(from3.getKeyValue().size()).setIvSizeBytes(12).setTagSizeBytes(16).setVariant(AesGcmProtoSerialization.b(protoKeySerialization.getOutputPrefixType())).build()).setKeyBytes(SecretBytes.copyFrom(from3.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException unused3) {
                    p5.j("Parsing AesGcmKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 0:
                PrimitiveConstructor primitiveConstructor = AesEaxKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.NO_PREFIX).build());
            case 1:
                PrimitiveConstructor primitiveConstructor2 = AesEaxKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.TINK).build());
            case 2:
                PrimitiveConstructor primitiveConstructor3 = AesEaxKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.NO_PREFIX).build());
            case 3:
            case 4:
            case 5:
            case 6:
            case 11:
            case 12:
            case 13:
            case 14:
            case 19:
            case 20:
            case 21:
            case 22:
            case 23:
            default:
                PrimitiveConstructor primitiveConstructor4 = AesGcmSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmSivParameters.builder().setKeySizeBytes(32).setVariant(AesGcmSivParameters.Variant.NO_PREFIX).build());
            case 7:
                PrimitiveConstructor primitiveConstructor5 = AesGcmHkdfStreamingKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(32).setDerivedAesGcmKeySizeBytes(32).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).build());
            case 8:
                PrimitiveConstructor primitiveConstructor6 = AesGcmHkdfStreamingKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(32).setDerivedAesGcmKeySizeBytes(32).setCiphertextSegmentSizeBytes(4096).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).build());
            case 9:
                PrimitiveConstructor primitiveConstructor7 = AesGcmHkdfStreamingKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(16).setDerivedAesGcmKeySizeBytes(16).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).build());
            case 10:
                PrimitiveConstructor primitiveConstructor8 = AesGcmHkdfStreamingKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(16).setDerivedAesGcmKeySizeBytes(16).setCiphertextSegmentSizeBytes(4096).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).build());
            case 15:
                PrimitiveConstructor primitiveConstructor9 = AesGcmKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build());
            case 16:
                PrimitiveConstructor primitiveConstructor10 = AesGcmKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.TINK).build());
            case 17:
                PrimitiveConstructor primitiveConstructor11 = AesGcmKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build());
            case 18:
                PrimitiveConstructor primitiveConstructor12 = AesGcmKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.TINK).build());
            case 24:
                PrimitiveConstructor primitiveConstructor13 = AesGcmSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmSivParameters.builder().setKeySizeBytes(16).setVariant(AesGcmSivParameters.Variant.NO_PREFIX).build());
            case 25:
                PrimitiveConstructor primitiveConstructor14 = AesGcmSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmSivParameters.builder().setKeySizeBytes(16).setVariant(AesGcmSivParameters.Variant.TINK).build());
            case 26:
                PrimitiveConstructor primitiveConstructor15 = AesGcmSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesGcmSivParameters.builder().setKeySizeBytes(32).setVariant(AesGcmSivParameters.Variant.TINK).build());
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Cipher get() {
        return com.google.crypto.tink.aead.subtle.AesGcmSiv.a();
    }
}
