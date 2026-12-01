package defpackage;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.jwt.JwtEcdsaParameters;
import com.google.crypto.tink.jwt.JwtEcdsaPrivateKey;
import com.google.crypto.tink.jwt.JwtEcdsaPublicKey;
import com.google.crypto.tink.jwt.JwtEcdsaSignKeyManager;
import com.google.crypto.tink.jwt.JwtHmacKey;
import com.google.crypto.tink.jwt.JwtHmacKeyManager;
import com.google.crypto.tink.jwt.JwtHmacParameters;
import com.google.crypto.tink.jwt.JwtRsaSsaPkcs1Parameters;
import com.google.crypto.tink.jwt.JwtRsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.jwt.JwtRsaSsaPkcs1PublicKey;
import com.google.crypto.tink.jwt.JwtRsaSsaPkcs1SignKeyManager;
import com.google.crypto.tink.jwt.JwtRsaSsaPssParameters;
import com.google.crypto.tink.jwt.JwtRsaSsaPssPrivateKey;
import com.google.crypto.tink.jwt.JwtRsaSsaPssPublicKey;
import com.google.crypto.tink.jwt.JwtRsaSsaPssSignKeyManager;
import com.google.crypto.tink.jwt.a;
import com.google.crypto.tink.jwt.b;
import com.google.crypto.tink.jwt.c;
import com.google.crypto.tink.jwt.d;
import com.google.crypto.tink.jwt.e;
import com.google.crypto.tink.jwt.f;
import com.google.crypto.tink.jwt.g;
import com.google.crypto.tink.jwt.h;
import com.google.crypto.tink.jwt.i;
import com.google.crypto.tink.jwt.j;
import com.google.crypto.tink.jwt.k;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.proto.JwtHmacKeyFormat;
import com.google.crypto.tink.proto.JwtRsaSsaPkcs1Algorithm;
import com.google.crypto.tink.proto.JwtRsaSsaPkcs1KeyFormat;
import com.google.crypto.tink.proto.JwtRsaSsaPssAlgorithm;
import com.google.crypto.tink.proto.JwtRsaSsaPssKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.subtle.EcdsaSignJce;
import com.google.crypto.tink.subtle.EcdsaVerifyJce;
import com.google.crypto.tink.subtle.PrfMac;
import com.google.crypto.tink.subtle.RsaSsaPkcs1SignJce;
import com.google.crypto.tink.subtle.RsaSsaPkcs1VerifyJce;
import com.google.crypto.tink.subtle.RsaSsaPssSignJce;
import com.google.crypto.tink.subtle.RsaSsaPssVerifyJce;
import com.google.crypto.tink.util.SecretBigInteger;
import com.google.crypto.tink.util.SecretBytes;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class qo0 implements KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, PrimitiveConstructor.PrimitiveConstructionFunction, TinkBugException.ThrowingSupplier, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction {
    public final /* synthetic */ byte a;

    public /* synthetic */ qo0(byte b) {
        this.a = b;
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        OutputPrefixType outputPrefixType;
        switch (this.a) {
            case 0:
                JwtEcdsaPublicKey jwtEcdsaPublicKey = (JwtEcdsaPublicKey) key;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtEcdsaPublicKey", a.c(jwtEcdsaPublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, jwtEcdsaPublicKey.getParameters().getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtEcdsaPublicKey.getIdRequirementOrNull());
            case 2:
                JwtEcdsaPrivateKey jwtEcdsaPrivateKey = (JwtEcdsaPrivateKey) key;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey", com.google.crypto.tink.proto.JwtEcdsaPrivateKey.newBuilder().setPublicKey(a.c(jwtEcdsaPrivateKey.getPublicKey())).setKeyValue(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(jwtEcdsaPrivateKey.getPrivateValue().getBigInteger(SecretKeyAccess.requireAccess(secretKeyAccess)), a.a(jwtEcdsaPrivateKey.getParameters().getAlgorithm())))).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, jwtEcdsaPrivateKey.getParameters().getKidStrategy().equals(JwtEcdsaParameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtEcdsaPrivateKey.getIdRequirementOrNull());
            case 12:
                JwtHmacKey jwtHmacKey = (JwtHmacKey) key;
                com.google.crypto.tink.proto.JwtHmacKey.Builder builderNewBuilder = com.google.crypto.tink.proto.JwtHmacKey.newBuilder();
                builderNewBuilder.setVersion(0).setAlgorithm(e.b(jwtHmacKey.getParameters().getAlgorithm())).setKeyValue(ByteString.copyFrom(jwtHmacKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess))));
                if (jwtHmacKey.getParameters().getKidStrategy().equals(JwtHmacParameters.KidStrategy.CUSTOM)) {
                    builderNewBuilder.setCustomKid(com.google.crypto.tink.proto.JwtHmacKey.CustomKid.newBuilder().setValue((String) jwtHmacKey.getKid().get()));
                    outputPrefixType = OutputPrefixType.RAW;
                } else {
                    outputPrefixType = null;
                }
                if (jwtHmacKey.getParameters().getKidStrategy().equals(JwtHmacParameters.KidStrategy.IGNORED)) {
                    outputPrefixType = OutputPrefixType.RAW;
                }
                if (jwtHmacKey.getParameters().getKidStrategy().equals(JwtHmacParameters.KidStrategy.BASE64_ENCODED_KEY_ID)) {
                    outputPrefixType = OutputPrefixType.TINK;
                }
                if (outputPrefixType != null) {
                    return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtHmacKey", builderNewBuilder.build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, outputPrefixType, jwtHmacKey.getIdRequirementOrNull());
                }
                throw new GeneralSecurityException("Unknown KID Strategy in " + jwtHmacKey.getParameters().getKidStrategy());
            case 16:
                JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKey = (JwtRsaSsaPkcs1PublicKey) key;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PublicKey", f.c(jwtRsaSsaPkcs1PublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, jwtRsaSsaPkcs1PublicKey.getParameters().getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtRsaSsaPkcs1PublicKey.getIdRequirementOrNull());
            case 18:
                JwtRsaSsaPkcs1PrivateKey jwtRsaSsaPkcs1PrivateKey = (JwtRsaSsaPkcs1PrivateKey) key;
                SecretKeyAccess secretKeyAccessRequireAccess = SecretKeyAccess.requireAccess(secretKeyAccess);
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey", com.google.crypto.tink.proto.JwtRsaSsaPkcs1PrivateKey.newBuilder().setVersion(0).setPublicKey(f.c(jwtRsaSsaPkcs1PrivateKey.getPublicKey())).setD(f.b(jwtRsaSsaPkcs1PrivateKey.getPrivateExponent(), secretKeyAccessRequireAccess)).setP(f.b(jwtRsaSsaPkcs1PrivateKey.getPrimeP(), secretKeyAccessRequireAccess)).setQ(f.b(jwtRsaSsaPkcs1PrivateKey.getPrimeQ(), secretKeyAccessRequireAccess)).setDp(f.b(jwtRsaSsaPkcs1PrivateKey.getPrimeExponentP(), secretKeyAccessRequireAccess)).setDq(f.b(jwtRsaSsaPkcs1PrivateKey.getPrimeExponentQ(), secretKeyAccessRequireAccess)).setCrt(f.b(jwtRsaSsaPkcs1PrivateKey.getCrtCoefficient(), secretKeyAccessRequireAccess)).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, jwtRsaSsaPkcs1PrivateKey.getParameters().getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtRsaSsaPkcs1PrivateKey.getIdRequirementOrNull());
            case 24:
                JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKey = (JwtRsaSsaPssPublicKey) key;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPublicKey", i.c(jwtRsaSsaPssPublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, jwtRsaSsaPssPublicKey.getParameters().getKidStrategy().equals(JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtRsaSsaPssPublicKey.getIdRequirementOrNull());
            default:
                JwtRsaSsaPssPrivateKey jwtRsaSsaPssPrivateKey = (JwtRsaSsaPssPrivateKey) key;
                SecretKeyAccess secretKeyAccessRequireAccess2 = SecretKeyAccess.requireAccess(secretKeyAccess);
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey", com.google.crypto.tink.proto.JwtRsaSsaPssPrivateKey.newBuilder().setVersion(0).setPublicKey(i.c(jwtRsaSsaPssPrivateKey.getPublicKey())).setD(i.b(jwtRsaSsaPssPrivateKey.getPrivateExponent(), secretKeyAccessRequireAccess2)).setP(i.b(jwtRsaSsaPssPrivateKey.getPrimeP(), secretKeyAccessRequireAccess2)).setQ(i.b(jwtRsaSsaPssPrivateKey.getPrimeQ(), secretKeyAccessRequireAccess2)).setDp(i.b(jwtRsaSsaPssPrivateKey.getPrimeExponentP(), secretKeyAccessRequireAccess2)).setDq(i.b(jwtRsaSsaPssPrivateKey.getPrimeExponentQ(), secretKeyAccessRequireAccess2)).setCrt(i.b(jwtRsaSsaPssPrivateKey.getCrtCoefficient(), secretKeyAccessRequireAccess2)).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, jwtRsaSsaPssPrivateKey.getParameters().getKidStrategy().equals(JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID) ? OutputPrefixType.TINK : OutputPrefixType.RAW, jwtRsaSsaPssPrivateKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) throws GeneralSecurityException {
        HmacParameters.HashType hashType;
        int i;
        switch (this.a) {
            case 4:
                JwtEcdsaPrivateKey jwtEcdsaPrivateKey = (JwtEcdsaPrivateKey) key;
                PrivateKeyManager privateKeyManager = JwtEcdsaSignKeyManager.a;
                PublicKeySign publicKeySignCreate = EcdsaSignJce.create(EcdsaPrivateKey.builder().setPublicKey(c.a(jwtEcdsaPrivateKey.getPublicKey())).setPrivateValue(jwtEcdsaPrivateKey.getPrivateValue()).build());
                jwtEcdsaPrivateKey.getParameters().getAlgorithm().getStandardName();
                return new so0(publicKeySignCreate);
            case 5:
                return new b(EcdsaVerifyJce.create(c.a((JwtEcdsaPublicKey) key)));
            case 9:
                JwtHmacKey jwtHmacKey = (JwtHmacKey) key;
                KeyManager keyManager = JwtHmacKeyManager.a;
                JwtHmacKeyManager.a(jwtHmacKey.getParameters());
                HmacKey.Builder builder = HmacKey.builder();
                HmacParameters.Builder keySizeBytes = HmacParameters.builder().setKeySizeBytes(jwtHmacKey.getParameters().getKeySizeBytes());
                JwtHmacParameters.Algorithm algorithm = jwtHmacKey.getParameters().getAlgorithm();
                JwtHmacParameters.Algorithm algorithm2 = JwtHmacParameters.Algorithm.HS256;
                if (algorithm.equals(algorithm2)) {
                    hashType = HmacParameters.HashType.SHA256;
                } else if (algorithm == JwtHmacParameters.Algorithm.HS384) {
                    hashType = HmacParameters.HashType.SHA384;
                } else {
                    if (algorithm != JwtHmacParameters.Algorithm.HS512) {
                        my1.i(algorithm, "Unsupported algorithm: ");
                        return null;
                    }
                    hashType = HmacParameters.HashType.SHA512;
                }
                HmacParameters.Builder hashType2 = keySizeBytes.setHashType(hashType);
                JwtHmacParameters.Algorithm algorithm3 = jwtHmacKey.getParameters().getAlgorithm();
                if (algorithm3.equals(algorithm2)) {
                    i = 32;
                } else if (algorithm3 == JwtHmacParameters.Algorithm.HS384) {
                    i = 48;
                } else {
                    if (algorithm3 != JwtHmacParameters.Algorithm.HS512) {
                        my1.i(algorithm3, "Unsupported algorithm: ");
                        return null;
                    }
                    i = 64;
                }
                return new d(PrfMac.create(builder.setParameters(hashType2.setTagSizeBytes(i).build()).setKeyBytes(jwtHmacKey.getKeyBytes()).build()), jwtHmacKey);
            case 20:
                JwtRsaSsaPkcs1PrivateKey jwtRsaSsaPkcs1PrivateKey = (JwtRsaSsaPkcs1PrivateKey) key;
                PrivateKeyManager privateKeyManager2 = JwtRsaSsaPkcs1SignKeyManager.a;
                PublicKeySign publicKeySignCreate2 = RsaSsaPkcs1SignJce.create(RsaSsaPkcs1PrivateKey.builder().setPublicKey(h.a(jwtRsaSsaPkcs1PrivateKey.getPublicKey())).setPrimes(jwtRsaSsaPkcs1PrivateKey.getPrimeP(), jwtRsaSsaPkcs1PrivateKey.getPrimeQ()).setPrivateExponent(jwtRsaSsaPkcs1PrivateKey.getPrivateExponent()).setPrimeExponents(jwtRsaSsaPkcs1PrivateKey.getPrimeExponentP(), jwtRsaSsaPkcs1PrivateKey.getPrimeExponentQ()).setCrtCoefficient(jwtRsaSsaPkcs1PrivateKey.getCrtCoefficient()).build());
                jwtRsaSsaPkcs1PrivateKey.getParameters().getAlgorithm().getStandardName();
                return new so0(publicKeySignCreate2);
            case 21:
                return new g(RsaSsaPkcs1VerifyJce.create(h.a((JwtRsaSsaPkcs1PublicKey) key)));
            case 28:
                JwtRsaSsaPssPrivateKey jwtRsaSsaPssPrivateKey = (JwtRsaSsaPssPrivateKey) key;
                PrivateKeyManager privateKeyManager3 = JwtRsaSsaPssSignKeyManager.a;
                PublicKeySign publicKeySignCreate3 = RsaSsaPssSignJce.create(RsaSsaPssPrivateKey.builder().setPublicKey(k.b(jwtRsaSsaPssPrivateKey.getPublicKey())).setPrimes(jwtRsaSsaPssPrivateKey.getPrimeP(), jwtRsaSsaPssPrivateKey.getPrimeQ()).setPrivateExponent(jwtRsaSsaPssPrivateKey.getPrivateExponent()).setPrimeExponents(jwtRsaSsaPssPrivateKey.getPrimeExponentP(), jwtRsaSsaPssPrivateKey.getPrimeExponentQ()).setCrtCoefficient(jwtRsaSsaPssPrivateKey.getCrtCoefficient()).build());
                jwtRsaSsaPssPrivateKey.getParameters().getAlgorithm().getStandardName();
                return new so0(publicKeySignCreate3);
            default:
                return new j(RsaSsaPssVerifyJce.create(k.b((JwtRsaSsaPssPublicKey) key)));
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 11:
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.JwtHmacKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to JwtHmacProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    JwtHmacKeyFormat from = JwtHmacKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Parsing HmacParameters failed: unknown Version " + from.getVersion());
                    }
                    JwtHmacParameters.KidStrategy kidStrategy = protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.TINK) ? JwtHmacParameters.KidStrategy.BASE64_ENCODED_KEY_ID : null;
                    if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.RAW)) {
                        kidStrategy = JwtHmacParameters.KidStrategy.IGNORED;
                    }
                    if (kidStrategy != null) {
                        return JwtHmacParameters.builder().setAlgorithm(e.a(from.getAlgorithm())).setKeySizeBytes(from.getKeySize()).setKidStrategy(kidStrategy).build();
                    }
                    p5.j("Invalid OutputPrefixType for JwtHmacKeyFormat");
                    return null;
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing HmacParameters failed: ", e);
                    return null;
                }
            case 15:
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to JwtRsaSsaPkcs1ProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    JwtRsaSsaPkcs1KeyFormat from2 = JwtRsaSsaPkcs1KeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    f.e(from2.getVersion());
                    JwtRsaSsaPkcs1Parameters.KidStrategy kidStrategy2 = protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.TINK) ? JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID : null;
                    if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.RAW)) {
                        kidStrategy2 = JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED;
                    }
                    if (kidStrategy2 != null) {
                        return JwtRsaSsaPkcs1Parameters.builder().setKidStrategy(kidStrategy2).setAlgorithm((JwtRsaSsaPkcs1Parameters.Algorithm) f.g.fromProtoEnum(from2.getAlgorithm())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from2.getPublicExponent().toByteArray())).setModulusSizeBits(from2.getModulusSizeInBits()).build();
                    }
                    p5.j("Invalid OutputPrefixType for JwtHmacKeyFormat");
                    return null;
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing JwtRsaSsaPkcs1Parameters failed: ", e2);
                    return null;
                }
            default:
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to JwtRsaSsaPssProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    JwtRsaSsaPssKeyFormat from3 = JwtRsaSsaPssKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    i.e(from3.getVersion());
                    JwtRsaSsaPssParameters.KidStrategy kidStrategy3 = protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.TINK) ? JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID : null;
                    if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType().equals(OutputPrefixType.RAW)) {
                        kidStrategy3 = JwtRsaSsaPssParameters.KidStrategy.IGNORED;
                    }
                    if (kidStrategy3 != null) {
                        return JwtRsaSsaPssParameters.builder().setKidStrategy(kidStrategy3).setAlgorithm((JwtRsaSsaPssParameters.Algorithm) i.g.fromProtoEnum(from3.getAlgorithm())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from3.getPublicExponent().toByteArray())).setModulusSizeBits(from3.getModulusSizeInBits()).build();
                    }
                    p5.j("Invalid OutputPrefixType for JwtHmacKeyFormat");
                    return null;
                } catch (InvalidProtocolBufferException e3) {
                    kq0.m("Parsing JwtRsaSsaPssParameters failed: ", e3);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) throws GeneralSecurityException {
        switch (this.a) {
            case 10:
                JwtHmacParameters jwtHmacParameters = (JwtHmacParameters) parameters;
                OutputPrefixType outputPrefixType = OutputPrefixType.TINK;
                if (jwtHmacParameters.getKidStrategy().equals(JwtHmacParameters.KidStrategy.IGNORED)) {
                    outputPrefixType = OutputPrefixType.RAW;
                }
                KeyTemplate.Builder typeUrl = KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.JwtHmacKey");
                if (!jwtHmacParameters.getKidStrategy().equals(JwtHmacParameters.KidStrategy.CUSTOM)) {
                    return ProtoParametersSerialization.create(typeUrl.setValue(JwtHmacKeyFormat.newBuilder().setVersion(0).setAlgorithm(e.b(jwtHmacParameters.getAlgorithm())).setKeySize(jwtHmacParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(outputPrefixType).build());
                }
                p5.j("Unable to serialize Parameters object with KidStrategy CUSTOM");
                return null;
            case 14:
                JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters = (JwtRsaSsaPkcs1Parameters) parameters;
                JwtRsaSsaPkcs1Parameters.KidStrategy kidStrategy = jwtRsaSsaPkcs1Parameters.getKidStrategy();
                JwtRsaSsaPkcs1Parameters.KidStrategy kidStrategy2 = JwtRsaSsaPkcs1Parameters.KidStrategy.BASE64_ENCODED_KEY_ID;
                OutputPrefixType outputPrefixType2 = kidStrategy.equals(kidStrategy2) ? OutputPrefixType.TINK : OutputPrefixType.RAW;
                KeyTemplate.Builder typeUrl2 = KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey");
                if (jwtRsaSsaPkcs1Parameters.getKidStrategy().equals(JwtRsaSsaPkcs1Parameters.KidStrategy.IGNORED) || jwtRsaSsaPkcs1Parameters.getKidStrategy().equals(kidStrategy2)) {
                    return ProtoParametersSerialization.create(typeUrl2.setValue(JwtRsaSsaPkcs1KeyFormat.newBuilder().setVersion(0).setAlgorithm((JwtRsaSsaPkcs1Algorithm) f.g.toProtoEnum(jwtRsaSsaPkcs1Parameters.getAlgorithm())).setModulusSizeInBits(jwtRsaSsaPkcs1Parameters.getModulusSizeBits()).setPublicExponent(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPkcs1Parameters.getPublicExponent()))).build().toByteString()).setOutputPrefixType(outputPrefixType2).build());
                }
                throw new GeneralSecurityException("Unable to serialize Parameters object with KidStrategy " + jwtRsaSsaPkcs1Parameters.getKidStrategy());
            default:
                JwtRsaSsaPssParameters jwtRsaSsaPssParameters = (JwtRsaSsaPssParameters) parameters;
                JwtRsaSsaPssParameters.KidStrategy kidStrategy3 = jwtRsaSsaPssParameters.getKidStrategy();
                JwtRsaSsaPssParameters.KidStrategy kidStrategy4 = JwtRsaSsaPssParameters.KidStrategy.BASE64_ENCODED_KEY_ID;
                OutputPrefixType outputPrefixType3 = kidStrategy3.equals(kidStrategy4) ? OutputPrefixType.TINK : OutputPrefixType.RAW;
                KeyTemplate.Builder typeUrl3 = KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey");
                if (jwtRsaSsaPssParameters.getKidStrategy().equals(JwtRsaSsaPssParameters.KidStrategy.IGNORED) || jwtRsaSsaPssParameters.getKidStrategy().equals(kidStrategy4)) {
                    return ProtoParametersSerialization.create(typeUrl3.setValue(JwtRsaSsaPssKeyFormat.newBuilder().setVersion(0).setAlgorithm((JwtRsaSsaPssAlgorithm) i.g.toProtoEnum(jwtRsaSsaPssParameters.getAlgorithm())).setModulusSizeInBits(jwtRsaSsaPssParameters.getModulusSizeBits()).setPublicExponent(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(jwtRsaSsaPssParameters.getPublicExponent()))).build().toByteString()).setOutputPrefixType(outputPrefixType3).build());
                }
                throw new GeneralSecurityException("Unable to serialize Parameters object with KidStrategy " + jwtRsaSsaPssParameters.getKidStrategy());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 1:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtEcdsaPublicKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EcdsaProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    return a.b(com.google.crypto.tink.proto.JwtEcdsaPublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry()), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull());
                } catch (InvalidProtocolBufferException unused) {
                    p5.j("Parsing EcdsaPublicKey failed");
                    return null;
                }
            case 3:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtEcdsaPrivateKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EcdsaProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.JwtEcdsaPrivateKey from = com.google.crypto.tink.proto.JwtEcdsaPrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        return JwtEcdsaPrivateKey.create(a.b(from.getPublicKey(), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull()), SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getKeyValue().toByteArray()), SecretKeyAccess.requireAccess(secretKeyAccess)));
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused2) {
                    p5.j("Parsing EcdsaPrivateKey failed");
                    return null;
                }
            case 13:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtHmacKey")) {
                    jj1.h("Wrong type URL in call to HmacProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.JwtHmacKey from2 = com.google.crypto.tink.proto.JwtHmacKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    JwtHmacParameters.Builder builder = JwtHmacParameters.builder();
                    JwtHmacKey.Builder builder2 = JwtHmacKey.builder();
                    if (protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.TINK)) {
                        if (from2.hasCustomKid()) {
                            throw new GeneralSecurityException("Keys serialized with OutputPrefixType TINK should not have a custom kid");
                        }
                        Integer idRequirementOrNull = protoKeySerialization.getIdRequirementOrNull();
                        if (idRequirementOrNull == null) {
                            throw new GeneralSecurityException("Keys serialized with OutputPrefixType TINK need an ID Requirement");
                        }
                        builder.setKidStrategy(JwtHmacParameters.KidStrategy.BASE64_ENCODED_KEY_ID);
                        builder2.setIdRequirement(idRequirementOrNull.intValue());
                    } else if (protoKeySerialization.getOutputPrefixType().equals(OutputPrefixType.RAW)) {
                        if (from2.hasCustomKid()) {
                            builder.setKidStrategy(JwtHmacParameters.KidStrategy.CUSTOM);
                            builder2.setCustomKid(from2.getCustomKid().getValue());
                        } else {
                            builder.setKidStrategy(JwtHmacParameters.KidStrategy.IGNORED);
                        }
                    }
                    builder.setAlgorithm(e.a(from2.getAlgorithm()));
                    builder.setKeySizeBytes(from2.getKeyValue().size());
                    return builder2.setKeyBytes(SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setParameters(builder.build()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused3) {
                    p5.j("Parsing HmacKey failed");
                    return null;
                }
            case 17:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PublicKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to JwtRsaSsaPkcs1ProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    return f.d(com.google.crypto.tink.proto.JwtRsaSsaPkcs1PublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry()), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull());
                } catch (InvalidProtocolBufferException unused4) {
                    p5.j("Parsing JwtRsaSsaPkcs1PublicKey failed");
                    return null;
                }
            case 19:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtRsaSsaPkcs1PrivateKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to JwtRsaSsaPkcs1ProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.JwtRsaSsaPkcs1PrivateKey from3 = com.google.crypto.tink.proto.JwtRsaSsaPkcs1PrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    f.e(from3.getVersion());
                    JwtRsaSsaPkcs1PublicKey jwtRsaSsaPkcs1PublicKeyD = f.d(from3.getPublicKey(), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull());
                    SecretKeyAccess secretKeyAccessRequireAccess = SecretKeyAccess.requireAccess(secretKeyAccess);
                    return JwtRsaSsaPkcs1PrivateKey.builder().setPublicKey(jwtRsaSsaPkcs1PublicKeyD).setPrimes(f.a(from3.getP(), secretKeyAccessRequireAccess), f.a(from3.getQ(), secretKeyAccessRequireAccess)).setPrivateExponent(f.a(from3.getD(), secretKeyAccessRequireAccess)).setPrimeExponents(f.a(from3.getDp(), secretKeyAccessRequireAccess), f.a(from3.getDq(), secretKeyAccessRequireAccess)).setCrtCoefficient(f.a(from3.getCrt(), secretKeyAccessRequireAccess)).build();
                } catch (InvalidProtocolBufferException unused5) {
                    p5.j("Parsing JwtRsaSsaPkcs1PrivateKey failed");
                    return null;
                }
            case 25:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPublicKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to JwtRsaSsaPssProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    return i.d(com.google.crypto.tink.proto.JwtRsaSsaPssPublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry()), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull());
                } catch (InvalidProtocolBufferException unused6) {
                    p5.j("Parsing JwtRsaSsaPssPublicKey failed");
                    return null;
                }
            default:
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.JwtRsaSsaPssPrivateKey")) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to JwtRsaSsaPssProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.JwtRsaSsaPssPrivateKey from4 = com.google.crypto.tink.proto.JwtRsaSsaPssPrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    i.e(from4.getVersion());
                    JwtRsaSsaPssPublicKey jwtRsaSsaPssPublicKeyD = i.d(from4.getPublicKey(), protoKeySerialization.getOutputPrefixType(), protoKeySerialization.getIdRequirementOrNull());
                    SecretKeyAccess secretKeyAccessRequireAccess2 = SecretKeyAccess.requireAccess(secretKeyAccess);
                    return JwtRsaSsaPssPrivateKey.builder().setPublicKey(jwtRsaSsaPssPublicKeyD).setPrimes(i.a(from4.getP(), secretKeyAccessRequireAccess2), i.a(from4.getQ(), secretKeyAccessRequireAccess2)).setPrivateExponent(i.a(from4.getD(), secretKeyAccessRequireAccess2)).setPrimeExponents(i.a(from4.getDp(), secretKeyAccessRequireAccess2), i.a(from4.getDq(), secretKeyAccessRequireAccess2)).setCrtCoefficient(i.a(from4.getCrt(), secretKeyAccessRequireAccess2)).build();
                } catch (InvalidProtocolBufferException unused7) {
                    p5.j("Parsing JwtRsaSsaPssPrivateKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 6:
                KeyManager keyManager = JwtHmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(JwtHmacParameters.builder().setKeySizeBytes(48).setKidStrategy(JwtHmacParameters.KidStrategy.IGNORED).setAlgorithm(JwtHmacParameters.Algorithm.HS384).build());
            case 7:
                KeyManager keyManager2 = JwtHmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(JwtHmacParameters.builder().setKeySizeBytes(32).setKidStrategy(JwtHmacParameters.KidStrategy.IGNORED).setAlgorithm(JwtHmacParameters.Algorithm.HS256).build());
            default:
                KeyManager keyManager3 = JwtHmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(JwtHmacParameters.builder().setKeySizeBytes(64).setKidStrategy(JwtHmacParameters.KidStrategy.IGNORED).setAlgorithm(JwtHmacParameters.Algorithm.HS512).build());
        }
    }
}
