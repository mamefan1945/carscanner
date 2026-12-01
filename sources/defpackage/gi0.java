package defpackage;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePrivateKey;
import com.google.crypto.tink.hybrid.HpkeProtoSerialization;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import com.google.crypto.tink.hybrid.internal.LegacyFullHybridDecrypt;
import com.google.crypto.tink.hybrid.internal.LegacyFullHybridEncrypt;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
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
import com.google.crypto.tink.jwt.JwtEcdsaParameters;
import com.google.crypto.tink.jwt.a;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacKeyManager;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.mac.MacConfig;
import com.google.crypto.tink.mac.internal.HmacProtoSerialization;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.prf.HmacPrfKeyManager;
import com.google.crypto.tink.prf.HmacPrfParameters;
import com.google.crypto.tink.prf.internal.HmacPrfProtoSerialization;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.HmacKeyFormat;
import com.google.crypto.tink.proto.HmacParams;
import com.google.crypto.tink.proto.HmacPrfKeyFormat;
import com.google.crypto.tink.proto.HpkeKeyFormat;
import com.google.crypto.tink.proto.JwtEcdsaKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.util.SecretBytes;
import java.io.IOException;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class gi0 implements TinkBugException.ThrowingSupplier, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, PrimitiveConstructor.PrimitiveConstructionFunction {
    public final /* synthetic */ byte a;

    public /* synthetic */ gi0(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj) {
        throw new AssertionError(obj);
    }

    public static /* synthetic */ void g(Object obj, String str) {
        throw new IllegalStateException(str + obj);
    }

    public static /* synthetic */ void h(Object obj, String str, Object obj2) throws GeneralSecurityException {
        throw new GeneralSecurityException(str + obj + obj2);
    }

    public static /* synthetic */ void i(String str) {
        throw new UnsupportedOperationException(str);
    }

    public static /* synthetic */ void j(String str, float f) {
        throw new IllegalArgumentException(str + f);
    }

    public static /* synthetic */ void k(String str, Object obj, Throwable th) {
        throw new RuntimeException(str + obj, th);
    }

    public static /* synthetic */ void l(String str) throws IOException {
        throw new IOException(str);
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 6:
                HmacPrfKey hmacPrfKey = (HmacPrfKey) key;
                ParametersSerializer parametersSerializer = HmacPrfProtoSerialization.a;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.HmacPrfKey", com.google.crypto.tink.proto.HmacPrfKey.newBuilder().setParams(HmacPrfProtoSerialization.a(hmacPrfKey.getParameters())).setKeyValue(ByteString.copyFrom(hmacPrfKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, hmacPrfKey.getIdRequirementOrNull());
            case 10:
                HmacKey hmacKey = (HmacKey) key;
                EnumTypeProtoConverter enumTypeProtoConverter = HmacProtoSerialization.a;
                com.google.crypto.tink.proto.HmacKey.Builder builderNewBuilder = com.google.crypto.tink.proto.HmacKey.newBuilder();
                HmacParameters parameters = hmacKey.getParameters();
                return ProtoKeySerialization.create(MacConfig.HMAC_TYPE_URL, builderNewBuilder.setParams(HmacParams.newBuilder().setTagSize(parameters.getCryptographicTagSizeBytes()).setHash((HashType) HmacProtoSerialization.b.toProtoEnum(parameters.getHashType())).build()).setKeyValue(ByteString.copyFrom(hmacKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, (OutputPrefixType) HmacProtoSerialization.a.toProtoEnum(hmacKey.getParameters().getVariant()), hmacKey.getIdRequirementOrNull());
            case 14:
                HpkePublicKey hpkePublicKey = (HpkePublicKey) key;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.HpkePublicKey", HpkeProtoSerialization.d(hpkePublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, (OutputPrefixType) HpkeProtoSerialization.g.toProtoEnum(hpkePublicKey.getParameters().getVariant()), hpkePublicKey.getIdRequirementOrNull());
            default:
                HpkePrivateKey hpkePrivateKey = (HpkePrivateKey) key;
                ParametersSerializer parametersSerializer2 = HpkeProtoSerialization.a;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.HpkePrivateKey", com.google.crypto.tink.proto.HpkePrivateKey.newBuilder().setVersion(0).setPublicKey(HpkeProtoSerialization.d(hpkePrivateKey.getPublicKey())).setPrivateKey(ByteString.copyFrom(hpkePrivateKey.getPrivateKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, (OutputPrefixType) HpkeProtoSerialization.g.toProtoEnum(hpkePrivateKey.a.getParameters().getVariant()), hpkePrivateKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        LegacyProtoKey legacyProtoKey = (LegacyProtoKey) key;
        switch (this.a) {
            case 19:
                return LegacyFullHybridDecrypt.create(legacyProtoKey);
            default:
                return LegacyFullHybridEncrypt.create(legacyProtoKey);
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 5:
                ParametersSerializer parametersSerializer = HmacPrfProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.HmacPrfKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to HmacPrfProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    HmacPrfKeyFormat from = HmacPrfKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType() == OutputPrefixType.RAW) {
                            return HmacPrfParameters.builder().setKeySizeBytes(from.getKeySize()).setHashType(HmacPrfProtoSerialization.b(from.getParams().getHash())).build();
                        }
                        p5.j("Parsing HmacPrfParameters failed: only RAW output prefix type is accepted");
                        return null;
                    }
                    throw new GeneralSecurityException("Parsing HmacPrfParameters failed: unknown Version " + from.getVersion());
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing HmacPrfParameters failed: ", e);
                    return null;
                }
            case 9:
                EnumTypeProtoConverter enumTypeProtoConverter = HmacProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, MacConfig.HMAC_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to HmacProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    HmacKeyFormat from2 = HmacKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() == 0) {
                        return HmacParameters.builder().setKeySizeBytes(from2.getKeySize()).setTagSizeBytes(from2.getParams().getTagSize()).setHashType((HmacParameters.HashType) HmacProtoSerialization.b.fromProtoEnum(from2.getParams().getHash())).setVariant((HmacParameters.Variant) HmacProtoSerialization.a.fromProtoEnum(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                    }
                    throw new GeneralSecurityException("Parsing HmacParameters failed: unknown Version " + from2.getVersion());
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing HmacParameters failed: ", e2);
                    return null;
                }
            case 13:
                ParametersSerializer parametersSerializer2 = HpkeProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.HpkePrivateKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to HpkeProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    return HpkeProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType(), HpkeKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()).getParams());
                } catch (InvalidProtocolBufferException e3) {
                    kq0.m("Parsing HpkeParameters failed: ", e3);
                    return null;
                }
            default:
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to JwtEcdsaParameters.parseParameters: ")));
                    return null;
                }
                try {
                    JwtEcdsaKeyFormat from3 = JwtEcdsaKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() != 0) {
                        throw new GeneralSecurityException("Parsing HmacParameters failed: unknown Version " + from3.getVersion());
                    }
                    JwtEcdsaParameters.KidStrategy kidStrategy = protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.TINK) ? JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID : null;
                    if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.RAW)) {
                        kidStrategy = JwtEcdsaParameters.KidStrategy.IGNORED;
                    }
                    if (kidStrategy != null) {
                        return JwtEcdsaParameters.builder().setAlgorithm(a.d(from3.getAlgorithm())).setKidStrategy(kidStrategy).build();
                    }
                    p5.j("Invalid OutputPrefixType for JwtHmacKeyFormat");
                    return null;
                } catch (InvalidProtocolBufferException e4) {
                    kq0.m("Parsing JwtEcdsaKeyFormat failed: ", e4);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) throws GeneralSecurityException {
        switch (this.a) {
            case 4:
                HmacPrfParameters hmacPrfParameters = (HmacPrfParameters) parameters;
                ParametersSerializer parametersSerializer = HmacPrfProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.HmacPrfKey").setValue(HmacPrfKeyFormat.newBuilder().setParams(HmacPrfProtoSerialization.a(hmacPrfParameters)).setKeySize(hmacPrfParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build());
            case 8:
                HmacParameters hmacParameters = (HmacParameters) parameters;
                EnumTypeProtoConverter enumTypeProtoConverter = HmacProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(MacConfig.HMAC_TYPE_URL).setValue(HmacKeyFormat.newBuilder().setParams(HmacParams.newBuilder().setTagSize(hmacParameters.getCryptographicTagSizeBytes()).setHash((HashType) HmacProtoSerialization.b.toProtoEnum(hmacParameters.getHashType())).build()).setKeySize(hmacParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType((OutputPrefixType) HmacProtoSerialization.a.toProtoEnum(hmacParameters.getVariant())).build());
            case 12:
                HpkeParameters hpkeParameters = (HpkeParameters) parameters;
                ParametersSerializer parametersSerializer2 = HpkeProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.HpkePrivateKey").setValue(HpkeKeyFormat.newBuilder().setParams(HpkeProtoSerialization.c(hpkeParameters)).build().toByteString()).setOutputPrefixType((OutputPrefixType) HpkeProtoSerialization.g.toProtoEnum(hpkeParameters.getVariant())).build());
            default:
                JwtEcdsaParameters jwtEcdsaParameters = (JwtEcdsaParameters) parameters;
                OutputPrefixType outputPrefixType = OutputPrefixType.TINK;
                JwtEcdsaParameters.KidStrategy kidStrategy = jwtEcdsaParameters.getKidStrategy();
                JwtEcdsaParameters.KidStrategy kidStrategy2 = JwtEcdsaParameters.KidStrategy.IGNORED;
                if (kidStrategy.equals(kidStrategy2)) {
                    outputPrefixType = OutputPrefixType.RAW;
                }
                KeyTemplate.Builder typeUrl = KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey");
                if (jwtEcdsaParameters.getKidStrategy().equals(kidStrategy2) || jwtEcdsaParameters.getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID)) {
                    return ProtoParametersSerialization.create(typeUrl.setValue(JwtEcdsaKeyFormat.newBuilder().setVersion(0).setAlgorithm(a.e(jwtEcdsaParameters.getAlgorithm())).build().toByteString()).setOutputPrefixType(outputPrefixType).build());
                }
                throw new GeneralSecurityException("Unable to serialize Parameters object with KidStrategy " + jwtEcdsaParameters.getKidStrategy());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 7:
                ParametersSerializer parametersSerializer = HmacPrfProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.HmacPrfKey")) {
                    jj1.h("Wrong type URL in call to HmacPrfProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.HmacPrfKey from = com.google.crypto.tink.proto.HmacPrfKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    if (protoKeySerialization.getIdRequirementOrNull() != null) {
                        throw new GeneralSecurityException("ID requirement must be null.");
                    }
                    return HmacPrfKey.builder().setParameters(HmacPrfParameters.builder().setKeySizeBytes(from.getKeyValue().size()).setHashType(HmacPrfProtoSerialization.b(from.getParams().getHash())).build()).setKeyBytes(SecretBytes.copyFrom(from.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).build();
                } catch (InvalidProtocolBufferException unused) {
                    p5.j("Parsing HmacPrfKey failed");
                    return null;
                }
            case 11:
                EnumTypeProtoConverter enumTypeProtoConverter = HmacProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(MacConfig.HMAC_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to HmacProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.HmacKey from2 = com.google.crypto.tink.proto.HmacKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return HmacKey.builder().setParameters(HmacParameters.builder().setKeySizeBytes(from2.getKeyValue().size()).setTagSizeBytes(from2.getParams().getTagSize()).setHashType((HmacParameters.HashType) HmacProtoSerialization.b.fromProtoEnum(from2.getParams().getHash())).setVariant((HmacParameters.Variant) HmacProtoSerialization.a.fromProtoEnum(protoKeySerialization.getOutputPrefixType())).build()).setKeyBytes(SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused2) {
                    p5.j("Parsing HmacKey failed");
                    return null;
                }
            case 15:
                ParametersSerializer parametersSerializer2 = HpkeProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.HpkePublicKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to HpkeProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.HpkePublicKey from3 = com.google.crypto.tink.proto.HpkePublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    HpkeParameters hpkeParametersB = HpkeProtoSerialization.b(protoKeySerialization.getOutputPrefixType(), from3.getParams());
                    return HpkePublicKey.create(hpkeParametersB, HpkeProtoSerialization.a(hpkeParametersB.a, from3.getPublicKey().toByteArray()), protoKeySerialization.getIdRequirementOrNull());
                } catch (InvalidProtocolBufferException unused3) {
                    p5.j("Parsing HpkePublicKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer3 = HpkeProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.HpkePrivateKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to HpkeProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.HpkePrivateKey from4 = com.google.crypto.tink.proto.HpkePrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from4.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    com.google.crypto.tink.proto.HpkePublicKey publicKey = from4.getPublicKey();
                    if (publicKey.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    HpkeParameters hpkeParametersB2 = HpkeProtoSerialization.b(protoKeySerialization.getOutputPrefixType(), publicKey.getParams());
                    return HpkePrivateKey.create(HpkePublicKey.create(hpkeParametersB2, HpkeProtoSerialization.a(hpkeParametersB2.a, publicKey.getPublicKey().toByteArray()), protoKeySerialization.getIdRequirementOrNull()), SecretBytes.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(BigIntegerEncoding.fromUnsignedBigEndianBytes(from4.getPrivateKey().toByteArray()), HpkeUtil.a(hpkeParametersB2.a)), SecretKeyAccess.requireAccess(secretKeyAccess)));
                } catch (InvalidProtocolBufferException unused4) {
                    p5.j("Parsing HpkePrivateKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 0:
                PrimitiveConstructor primitiveConstructor = HmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(32).setHashType(HmacParameters.HashType.SHA256).setVariant(HmacParameters.Variant.TINK).build());
            case 1:
                PrimitiveConstructor primitiveConstructor2 = HmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacParameters.builder().setKeySizeBytes(32).setTagSizeBytes(16).setHashType(HmacParameters.HashType.SHA256).setVariant(HmacParameters.Variant.TINK).build());
            case 2:
                PrimitiveConstructor primitiveConstructor3 = HmacPrfKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacPrfParameters.builder().setKeySizeBytes(32).setHashType(HmacPrfParameters.HashType.SHA256).build());
            default:
                PrimitiveConstructor primitiveConstructor4 = HmacPrfKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacPrfParameters.builder().setKeySizeBytes(64).setHashType(HmacPrfParameters.HashType.SHA512).build());
        }
    }
}
