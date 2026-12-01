package defpackage;

import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesCtrHmacAeadKeyManager;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesEaxKeyManager;
import com.google.crypto.tink.aead.AesEaxParameters;
import com.google.crypto.tink.aead.internal.AesCtrHmacAeadProtoSerialization;
import com.google.crypto.tink.aead.internal.LegacyFullAead;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.AesCmacKeyManager;
import com.google.crypto.tink.mac.AesCmacParameters;
import com.google.crypto.tink.mac.internal.AesCmacProtoSerialization;
import com.google.crypto.tink.mac.internal.ChunkedAesCmacImpl;
import com.google.crypto.tink.prf.AesCmacPrfKey;
import com.google.crypto.tink.prf.AesCmacPrfKeyManager;
import com.google.crypto.tink.prf.AesCmacPrfParameters;
import com.google.crypto.tink.prf.internal.AesCmacPrfProtoSerialization;
import com.google.crypto.tink.proto.AesCmacKeyFormat;
import com.google.crypto.tink.proto.AesCmacParams;
import com.google.crypto.tink.proto.AesCmacPrfKeyFormat;
import com.google.crypto.tink.proto.AesCtrHmacAeadKeyFormat;
import com.google.crypto.tink.proto.AesCtrHmacStreamingKeyFormat;
import com.google.crypto.tink.proto.AesCtrKey;
import com.google.crypto.tink.proto.AesCtrKeyFormat;
import com.google.crypto.tink.proto.AesCtrParams;
import com.google.crypto.tink.proto.HmacKey;
import com.google.crypto.tink.proto.HmacKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKey;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKeyManager;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingParameters;
import com.google.crypto.tink.streamingaead.StreamingAeadConfig;
import com.google.crypto.tink.streamingaead.internal.AesCtrHmacStreamingProtoSerialization;
import com.google.crypto.tink.subtle.PrfAesCmac;
import com.google.crypto.tink.subtle.PrfMac;
import com.google.crypto.tink.util.SecretBytes;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class z3 implements PrimitiveConstructor.PrimitiveConstructionFunction, TinkBugException.ThrowingSupplier, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction {
    public final /* synthetic */ byte a;

    public /* synthetic */ z3(byte b) {
        this.a = b;
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 9:
                AesCmacPrfKey aesCmacPrfKey = (AesCmacPrfKey) key;
                ParametersSerializer parametersSerializer = AesCmacPrfProtoSerialization.a;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.AesCmacPrfKey", com.google.crypto.tink.proto.AesCmacPrfKey.newBuilder().setKeyValue(ByteString.copyFrom(aesCmacPrfKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, aesCmacPrfKey.getIdRequirementOrNull());
            case 13:
                AesCmacKey aesCmacKey = (AesCmacKey) key;
                ParametersSerializer parametersSerializer2 = AesCmacProtoSerialization.a;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.AesCmacKey", com.google.crypto.tink.proto.AesCmacKey.newBuilder().setParams(AesCmacParams.newBuilder().setTagSize(aesCmacKey.getParameters().getCryptographicTagSizeBytes()).build()).setKeyValue(ByteString.copyFrom(aesCmacKey.getAesKey().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesCmacProtoSerialization.a(aesCmacKey.getParameters().getVariant()), aesCmacKey.getIdRequirementOrNull());
            case 19:
                AesCtrHmacAeadKey aesCtrHmacAeadKey = (AesCtrHmacAeadKey) key;
                ParametersSerializer parametersSerializer3 = AesCtrHmacAeadProtoSerialization.a;
                return ProtoKeySerialization.create(AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL, com.google.crypto.tink.proto.AesCtrHmacAeadKey.newBuilder().setAesCtrKey(AesCtrKey.newBuilder().setParams(AesCtrParams.newBuilder().setIvSize(aesCtrHmacAeadKey.getParameters().getIvSizeBytes()).build()).setKeyValue(ByteString.copyFrom(aesCtrHmacAeadKey.getAesKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build()).setHmacKey(HmacKey.newBuilder().setParams(AesCtrHmacAeadProtoSerialization.a(aesCtrHmacAeadKey.getParameters())).setKeyValue(ByteString.copyFrom(aesCtrHmacAeadKey.getHmacKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build()).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesCtrHmacAeadProtoSerialization.c(aesCtrHmacAeadKey.getParameters().getVariant()), aesCtrHmacAeadKey.getIdRequirementOrNull());
            default:
                AesCtrHmacStreamingKey aesCtrHmacStreamingKey = (AesCtrHmacStreamingKey) key;
                ParametersSerializer parametersSerializer4 = AesCtrHmacStreamingProtoSerialization.a;
                return ProtoKeySerialization.create(StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL, com.google.crypto.tink.proto.AesCtrHmacStreamingKey.newBuilder().setKeyValue(ByteString.copyFrom(aesCtrHmacStreamingKey.getInitialKeyMaterial().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).setParams(AesCtrHmacStreamingProtoSerialization.d(aesCtrHmacStreamingKey.getParameters())).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, aesCtrHmacStreamingKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) throws GeneralSecurityException {
        switch (this.a) {
            case 0:
                return LegacyFullAead.create((LegacyProtoKey) key);
            case 1:
                AesCmacKey aesCmacKey = (AesCmacKey) key;
                e4 e4Var = AesCmacKeyManager.a;
                if (aesCmacKey.getParameters().getKeySizeBytes() == 32) {
                    return new ChunkedAesCmacImpl(aesCmacKey);
                }
                p5.j("AesCmacKey size wrong, must be 32 bytes");
                return null;
            case 2:
                AesCmacKey aesCmacKey2 = (AesCmacKey) key;
                e4 e4Var2 = AesCmacKeyManager.a;
                if (aesCmacKey2.getParameters().getKeySizeBytes() == 32) {
                    return PrfMac.create(aesCmacKey2);
                }
                p5.j("AesCmacKey size wrong, must be 32 bytes");
                return null;
            default:
                AesCmacPrfKey aesCmacPrfKey = (AesCmacPrfKey) key;
                PrimitiveConstructor primitiveConstructor = AesCmacPrfKeyManager.a;
                if (aesCmacPrfKey.getParameters().getKeySizeBytes() == 32) {
                    return PrfAesCmac.create(aesCmacPrfKey);
                }
                p5.j("Key size must be 32 bytes");
                return null;
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 8:
                ParametersSerializer parametersSerializer = AesCmacPrfProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.AesCmacPrfKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesCmacPrfProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesCmacPrfKeyFormat from = AesCmacPrfKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType() == OutputPrefixType.RAW) {
                            return AesCmacPrfParameters.create(from.getKeySize());
                        }
                        p5.j("Parsing AesCmacPrfParameters failed: only RAW output prefix type is accepted");
                        return null;
                    }
                    throw new GeneralSecurityException("Parsing AesCmacPrfParameters failed: unknown Version " + from.getVersion());
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing AesCmacPrfParameters failed: ", e);
                    return null;
                }
            case 12:
                ParametersSerializer parametersSerializer2 = AesCmacProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.AesCmacKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesCmacProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesCmacKeyFormat from2 = AesCmacKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    return AesCmacParameters.builder().setKeySizeBytes(from2.getKeySize()).setTagSizeBytes(from2.getParams().getTagSize()).setVariant(AesCmacProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing AesCmacParameters failed: ", e2);
                    return null;
                }
            case 18:
                ParametersSerializer parametersSerializer3 = AesCtrHmacAeadProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesCtrHmacAeadProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    AesCtrHmacAeadKeyFormat from3 = AesCtrHmacAeadKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getHmacKeyFormat().getVersion() == 0) {
                        return AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(from3.getAesCtrKeyFormat().getKeySize()).setHmacKeySizeBytes(from3.getHmacKeyFormat().getKeySize()).setIvSizeBytes(from3.getAesCtrKeyFormat().getParams().getIvSize()).setTagSizeBytes(from3.getHmacKeyFormat().getParams().getTagSize()).setHashType(AesCtrHmacAeadProtoSerialization.b(from3.getHmacKeyFormat().getParams().getHash())).setVariant(AesCtrHmacAeadProtoSerialization.d(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                    }
                    p5.j("Only version 0 keys are accepted");
                    return null;
                } catch (InvalidProtocolBufferException e3) {
                    kq0.m("Parsing AesCtrHmacAeadParameters failed: ", e3);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer4 = AesCtrHmacStreamingProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesCtrHmacStreamingParameters.parseParameters: ")));
                    return null;
                }
                try {
                    AesCtrHmacStreamingKeyFormat from4 = AesCtrHmacStreamingKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    return AesCtrHmacStreamingProtoSerialization.b(from4.getParams(), from4.getKeySize());
                } catch (InvalidProtocolBufferException e4) {
                    kq0.m("Parsing AesCtrHmacStreamingParameters failed: ", e4);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 7:
                ParametersSerializer parametersSerializer = AesCmacPrfProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.AesCmacPrfKey").setValue(AesCmacPrfKeyFormat.newBuilder().setKeySize(((AesCmacPrfParameters) parameters).getKeySizeBytes()).build().toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build());
            case 11:
                AesCmacParameters aesCmacParameters = (AesCmacParameters) parameters;
                ParametersSerializer parametersSerializer2 = AesCmacProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.AesCmacKey").setValue(AesCmacKeyFormat.newBuilder().setParams(AesCmacParams.newBuilder().setTagSize(aesCmacParameters.getCryptographicTagSizeBytes()).build()).setKeySize(aesCmacParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(AesCmacProtoSerialization.a(aesCmacParameters.getVariant())).build());
            case 17:
                AesCtrHmacAeadParameters aesCtrHmacAeadParameters = (AesCtrHmacAeadParameters) parameters;
                ParametersSerializer parametersSerializer3 = AesCtrHmacAeadProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL).setValue(AesCtrHmacAeadKeyFormat.newBuilder().setAesCtrKeyFormat(AesCtrKeyFormat.newBuilder().setParams(AesCtrParams.newBuilder().setIvSize(aesCtrHmacAeadParameters.getIvSizeBytes()).build()).setKeySize(aesCtrHmacAeadParameters.getAesKeySizeBytes()).build()).setHmacKeyFormat(HmacKeyFormat.newBuilder().setParams(AesCtrHmacAeadProtoSerialization.a(aesCtrHmacAeadParameters)).setKeySize(aesCtrHmacAeadParameters.getHmacKeySizeBytes()).build()).build().toByteString()).setOutputPrefixType(AesCtrHmacAeadProtoSerialization.c(aesCtrHmacAeadParameters.getVariant())).build());
            default:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters = (AesCtrHmacStreamingParameters) parameters;
                ParametersSerializer parametersSerializer4 = AesCtrHmacStreamingProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL).setValue(AesCtrHmacStreamingKeyFormat.newBuilder().setKeySize(aesCtrHmacStreamingParameters.getKeySizeBytes()).setParams(AesCtrHmacStreamingProtoSerialization.d(aesCtrHmacStreamingParameters)).build().toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 10:
                ParametersSerializer parametersSerializer = AesCmacPrfProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.AesCmacPrfKey")) {
                    jj1.h("Wrong type URL in call to AesCmacPrfProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesCmacPrfKey from = com.google.crypto.tink.proto.AesCmacPrfKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    if (protoKeySerialization.getIdRequirementOrNull() == null) {
                        return AesCmacPrfKey.create(AesCmacPrfParameters.create(from.getKeyValue().size()), SecretBytes.copyFrom(from.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)));
                    }
                    throw new GeneralSecurityException("ID requirement must be null.");
                } catch (InvalidProtocolBufferException unused) {
                    p5.j("Parsing AesCmacPrfKey failed");
                    return null;
                }
            case 14:
                ParametersSerializer parametersSerializer2 = AesCmacProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.AesCmacKey")) {
                    jj1.h("Wrong type URL in call to AesCmacProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesCmacKey from2 = com.google.crypto.tink.proto.AesCmacKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return AesCmacKey.builder().setParameters(AesCmacParameters.builder().setKeySizeBytes(from2.getKeyValue().size()).setTagSizeBytes(from2.getParams().getTagSize()).setVariant(AesCmacProtoSerialization.b(protoKeySerialization.getOutputPrefixType())).build()).setAesKeyBytes(SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused2) {
                    p5.j("Parsing AesCmacKey failed");
                    return null;
                }
            case 20:
                ParametersSerializer parametersSerializer3 = AesCtrHmacAeadProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.AES_CTR_HMAC_AEAD_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesCtrHmacAeadProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesCtrHmacAeadKey from3 = com.google.crypto.tink.proto.AesCtrHmacAeadKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    if (from3.getAesCtrKey().getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys inner AES CTR keys are accepted");
                    }
                    if (from3.getHmacKey().getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys inner HMAC keys are accepted");
                    }
                    return AesCtrHmacAeadKey.builder().setParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(from3.getAesCtrKey().getKeyValue().size()).setHmacKeySizeBytes(from3.getHmacKey().getKeyValue().size()).setIvSizeBytes(from3.getAesCtrKey().getParams().getIvSize()).setTagSizeBytes(from3.getHmacKey().getParams().getTagSize()).setHashType(AesCtrHmacAeadProtoSerialization.b(from3.getHmacKey().getParams().getHash())).setVariant(AesCtrHmacAeadProtoSerialization.d(protoKeySerialization.getOutputPrefixType())).build()).setAesKeyBytes(SecretBytes.copyFrom(from3.getAesCtrKey().getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setHmacKeyBytes(SecretBytes.copyFrom(from3.getHmacKey().getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException unused3) {
                    p5.j("Parsing AesCtrHmacAeadKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer4 = AesCtrHmacStreamingProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(StreamingAeadConfig.AES_CTR_HMAC_STREAMINGAEAD_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesCtrHmacStreamingParameters.parseParameters");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesCtrHmacStreamingKey from4 = com.google.crypto.tink.proto.AesCtrHmacStreamingKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from4.getVersion() == 0) {
                        return AesCtrHmacStreamingKey.create(AesCtrHmacStreamingProtoSerialization.b(from4.getParams(), from4.getKeyValue().size()), SecretBytes.copyFrom(from4.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)));
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused4) {
                    p5.j("Parsing AesCtrHmacStreamingKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 3:
                e4 e4Var = AesCmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesCmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesCmacParameters.Variant.TINK).build());
            case 4:
                e4 e4Var2 = AesCmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesCmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setVariant(AesCmacParameters.Variant.NO_PREFIX).build());
            case 5:
                PrimitiveConstructor primitiveConstructor = AesCmacPrfKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesCmacPrfParameters.create(32));
            case 15:
                PrimitiveConstructor primitiveConstructor2 = AesCtrHmacAeadKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(32).setHmacKeySizeBytes(32).setIvSizeBytes(16).setTagSizeBytes(32).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.TINK).build());
            case 16:
                PrimitiveConstructor primitiveConstructor3 = AesCtrHmacAeadKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setIvSizeBytes(16).setTagSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.TINK).build());
            case 21:
                PrimitiveConstructor primitiveConstructor4 = AesCtrHmacStreamingKeyManager.a;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(32).setDerivedKeySizeBytes(32);
                AesCtrHmacStreamingParameters.HashType hashType = AesCtrHmacStreamingParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(derivedKeySizeBytes.setHkdfHashType(hashType).setHmacHashType(hashType).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(4096).build());
            case 22:
                PrimitiveConstructor primitiveConstructor5 = AesCtrHmacStreamingKeyManager.a;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes2 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(16).setDerivedKeySizeBytes(16);
                AesCtrHmacStreamingParameters.HashType hashType2 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(derivedKeySizeBytes2.setHkdfHashType(hashType2).setHmacHashType(hashType2).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(4096).build());
            case 23:
                PrimitiveConstructor primitiveConstructor6 = AesCtrHmacStreamingKeyManager.a;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes3 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(16).setDerivedKeySizeBytes(16);
                AesCtrHmacStreamingParameters.HashType hashType3 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(derivedKeySizeBytes3.setHkdfHashType(hashType3).setHmacHashType(hashType3).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build());
            case 24:
                PrimitiveConstructor primitiveConstructor7 = AesCtrHmacStreamingKeyManager.a;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes4 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(32).setDerivedKeySizeBytes(32);
                AesCtrHmacStreamingParameters.HashType hashType4 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(derivedKeySizeBytes4.setHkdfHashType(hashType4).setHmacHashType(hashType4).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build());
            default:
                PrimitiveConstructor primitiveConstructor8 = AesEaxKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesEaxParameters.builder().setIvSizeBytes(16).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesEaxParameters.Variant.TINK).build());
        }
    }
}
