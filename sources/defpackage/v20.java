package defpackage;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.hybrid.EciesPrivateKey;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.HybridConfig;
import com.google.crypto.tink.hybrid.internal.EciesProtoSerialization;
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
import com.google.crypto.tink.mac.HmacKeyManager;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.prf.HkdfPrfKey;
import com.google.crypto.tink.prf.HkdfPrfKeyManager;
import com.google.crypto.tink.prf.HkdfPrfParameters;
import com.google.crypto.tink.prf.internal.HkdfPrfProtoSerialization;
import com.google.crypto.tink.proto.EciesAeadHkdfKeyFormat;
import com.google.crypto.tink.proto.EciesAeadHkdfPrivateKey;
import com.google.crypto.tink.proto.EciesAeadHkdfPublicKey;
import com.google.crypto.tink.proto.Ed25519KeyFormat;
import com.google.crypto.tink.proto.HkdfPrfKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.Ed25519PrivateKeyManager;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.signature.internal.Ed25519ProtoSerialization;
import com.google.crypto.tink.subtle.prf.HkdfStreamingPrf;
import com.google.crypto.tink.subtle.prf.PrfImpl;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBigInteger;
import com.google.crypto.tink.util.SecretBytes;
import java.io.IOException;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class v20 implements ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, TinkBugException.ThrowingSupplier, PrimitiveConstructor.PrimitiveConstructionFunction {
    public final /* synthetic */ byte a;

    public /* synthetic */ v20(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj) {
        StringBuilder sb = new StringBuilder();
        sb.append(obj);
        sb.append((Object) " is a reserved key for the encryption keyset.");
        throw new SecurityException(sb.toString());
    }

    public static /* synthetic */ void g(Object obj, String str) throws IOException {
        throw new IOException(str + obj);
    }

    public static /* synthetic */ void h(String str) {
        throw new IndexOutOfBoundsException(str);
    }

    public static /* synthetic */ void i(String str, Object obj, Throwable th) {
        throw new SecurityException(str + obj, th);
    }

    public static /* synthetic */ void j(String str, Throwable th) {
        throw new IllegalStateException(str, th);
    }

    public static /* synthetic */ void k(Object obj, String str) {
        throw new IllegalArgumentException(str + obj);
    }

    public static /* synthetic */ void l(String str, Object obj, Throwable th) {
        throw new IllegalArgumentException(str + obj, th);
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 2:
                EciesPublicKey eciesPublicKey = (EciesPublicKey) key;
                return ProtoKeySerialization.create(HybridConfig.ECIES_AEAD_HKDF_PUBLIC_KEY_TYPE_URL, EciesProtoSerialization.d(eciesPublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, (OutputPrefixType) EciesProtoSerialization.g.toProtoEnum(eciesPublicKey.getParameters().getVariant()), eciesPublicKey.getIdRequirementOrNull());
            case 4:
                EciesPrivateKey eciesPrivateKey = (EciesPrivateKey) key;
                ParametersSerializer parametersSerializer = EciesProtoSerialization.a;
                EciesAeadHkdfPrivateKey.Builder publicKey = EciesAeadHkdfPrivateKey.newBuilder().setVersion(0).setPublicKey(EciesProtoSerialization.d(eciesPrivateKey.getPublicKey()));
                EciesPublicKey eciesPublicKey2 = eciesPrivateKey.a;
                if (eciesPublicKey2.getParameters().getCurveType().equals(EciesParameters.CurveType.X25519)) {
                    publicKey.setKeyValue(ByteString.copyFrom(eciesPrivateKey.getX25519PrivateKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess))));
                } else {
                    publicKey.setKeyValue(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(eciesPrivateKey.getNistPrivateKeyValue().getBigInteger(SecretKeyAccess.requireAccess(secretKeyAccess)), EciesProtoSerialization.b(eciesPublicKey2.getParameters().getCurveType()))));
                }
                return ProtoKeySerialization.create(HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL, publicKey.build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, (OutputPrefixType) EciesProtoSerialization.g.toProtoEnum(eciesPublicKey2.getParameters().getVariant()), eciesPrivateKey.getIdRequirementOrNull());
            case 10:
                Ed25519PublicKey ed25519PublicKey = (Ed25519PublicKey) key;
                ParametersSerializer parametersSerializer2 = Ed25519ProtoSerialization.a;
                return ProtoKeySerialization.create(SignatureConfig.ED25519_PUBLIC_KEY_TYPE_URL, com.google.crypto.tink.proto.Ed25519PublicKey.newBuilder().setKeyValue(ByteString.copyFrom(ed25519PublicKey.getPublicKeyBytes().toByteArray())).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, (OutputPrefixType) Ed25519ProtoSerialization.g.toProtoEnum(ed25519PublicKey.getParameters().getVariant()), ed25519PublicKey.getIdRequirementOrNull());
            case 12:
                Ed25519PrivateKey ed25519PrivateKey = (Ed25519PrivateKey) key;
                ParametersSerializer parametersSerializer3 = Ed25519ProtoSerialization.a;
                return ProtoKeySerialization.create(SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL, com.google.crypto.tink.proto.Ed25519PrivateKey.newBuilder().setPublicKey(com.google.crypto.tink.proto.Ed25519PublicKey.newBuilder().setKeyValue(ByteString.copyFrom(ed25519PrivateKey.getPublicKey().getPublicKeyBytes().toByteArray())).build()).setKeyValue(ByteString.copyFrom(ed25519PrivateKey.getPrivateKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, (OutputPrefixType) Ed25519ProtoSerialization.g.toProtoEnum(ed25519PrivateKey.getParameters().getVariant()), ed25519PrivateKey.getIdRequirementOrNull());
            default:
                HkdfPrfKey hkdfPrfKey = (HkdfPrfKey) key;
                ParametersSerializer parametersSerializer4 = HkdfPrfProtoSerialization.a;
                return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.HkdfPrfKey", com.google.crypto.tink.proto.HkdfPrfKey.newBuilder().setParams(HkdfPrfProtoSerialization.a(hkdfPrfKey.getParameters())).setKeyValue(ByteString.copyFrom(hkdfPrfKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, OutputPrefixType.RAW, hkdfPrfKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        HkdfPrfKey hkdfPrfKey = (HkdfPrfKey) key;
        switch (this.a) {
            case 22:
                PrimitiveConstructor primitiveConstructor = HkdfPrfKeyManager.a;
                HkdfPrfKeyManager.a(hkdfPrfKey.getParameters());
                return HkdfStreamingPrf.create(hkdfPrfKey);
            default:
                PrimitiveConstructor primitiveConstructor2 = HkdfPrfKeyManager.a;
                HkdfPrfKeyManager.a(hkdfPrfKey.getParameters());
                return PrfImpl.wrap(HkdfStreamingPrf.create(hkdfPrfKey));
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 1:
                ParametersSerializer parametersSerializer = EciesProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to EciesProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    return EciesProtoSerialization.a(protoParametersSerialization.getKeyTemplate().getOutputPrefixType(), EciesAeadHkdfKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()).getParams());
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing EciesParameters failed: ", e);
                    return null;
                }
            case 9:
                ParametersSerializer parametersSerializer2 = Ed25519ProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to Ed25519ProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    if (Ed25519KeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry()).getVersion() == 0) {
                        return Ed25519Parameters.create((Ed25519Parameters.Variant) Ed25519ProtoSerialization.g.fromProtoEnum(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()));
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing Ed25519Parameters failed: ", e2);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer3 = HkdfPrfProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.HkdfPrfKey")) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to HkdfPrfProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    HkdfPrfKeyFormat from = HkdfPrfKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType() == OutputPrefixType.RAW) {
                            return HkdfPrfParameters.builder().setKeySizeBytes(from.getKeySize()).setHashType(HkdfPrfProtoSerialization.b(from.getParams().getHash())).setSalt(Bytes.copyFrom(from.getParams().getSalt().toByteArray())).build();
                        }
                        p5.j("Parsing HkdfPrfParameters failed: only RAW output prefix type is accepted");
                        return null;
                    }
                    throw new GeneralSecurityException("Parsing HkdfPrfParameters failed: unknown Version " + from.getVersion());
                } catch (InvalidProtocolBufferException e3) {
                    kq0.m("Parsing HkdfPrfParameters failed: ", e3);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 0:
                EciesParameters eciesParameters = (EciesParameters) parameters;
                ParametersSerializer parametersSerializer = EciesProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL).setValue(EciesAeadHkdfKeyFormat.newBuilder().setParams(EciesProtoSerialization.c(eciesParameters)).build().toByteString()).setOutputPrefixType((OutputPrefixType) EciesProtoSerialization.g.toProtoEnum(eciesParameters.getVariant())).build());
            case 8:
                ParametersSerializer parametersSerializer2 = Ed25519ProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL).setValue(Ed25519KeyFormat.getDefaultInstance().toByteString()).setOutputPrefixType((OutputPrefixType) Ed25519ProtoSerialization.g.toProtoEnum(((Ed25519Parameters) parameters).getVariant())).build());
            default:
                HkdfPrfParameters hkdfPrfParameters = (HkdfPrfParameters) parameters;
                ParametersSerializer parametersSerializer3 = HkdfPrfProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.HkdfPrfKey").setValue(HkdfPrfKeyFormat.newBuilder().setParams(HkdfPrfProtoSerialization.a(hkdfPrfParameters)).setKeySize(hkdfPrfParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(OutputPrefixType.RAW).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 3:
                ParametersSerializer parametersSerializer = EciesProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(HybridConfig.ECIES_AEAD_HKDF_PUBLIC_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EciesProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    EciesAeadHkdfPublicKey from = EciesAeadHkdfPublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    EciesParameters eciesParametersA = EciesProtoSerialization.a(protoKeySerialization.getOutputPrefixType(), from.getParams());
                    if (!eciesParametersA.getCurveType().equals(EciesParameters.CurveType.X25519)) {
                        return EciesPublicKey.createForNistCurve(eciesParametersA, new ECPoint(BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getX().toByteArray()), BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getY().toByteArray())), protoKeySerialization.getIdRequirementOrNull());
                    }
                    if (from.getY().isEmpty()) {
                        return EciesPublicKey.createForCurveX25519(eciesParametersA, Bytes.copyFrom(from.getX().toByteArray()), protoKeySerialization.getIdRequirementOrNull());
                    }
                    throw new GeneralSecurityException("Y must be empty for X25519 points");
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused) {
                    p5.j("Parsing EcdsaPublicKey failed");
                    return null;
                }
            case 5:
                ParametersSerializer parametersSerializer2 = EciesProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(HybridConfig.ECIES_AEAD_HKDF_PRIVATE_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EciesProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    EciesAeadHkdfPrivateKey from2 = EciesAeadHkdfPrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    EciesAeadHkdfPublicKey publicKey = from2.getPublicKey();
                    if (publicKey.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    EciesParameters eciesParametersA2 = EciesProtoSerialization.a(protoKeySerialization.getOutputPrefixType(), publicKey.getParams());
                    return eciesParametersA2.getCurveType().equals(EciesParameters.CurveType.X25519) ? EciesPrivateKey.createForCurveX25519(EciesPublicKey.createForCurveX25519(eciesParametersA2, Bytes.copyFrom(publicKey.getX().toByteArray()), protoKeySerialization.getIdRequirementOrNull()), SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))) : EciesPrivateKey.createForNistCurve(EciesPublicKey.createForNistCurve(eciesParametersA2, new ECPoint(BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getX().toByteArray()), BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getY().toByteArray())), protoKeySerialization.getIdRequirementOrNull()), SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(from2.getKeyValue().toByteArray()), SecretKeyAccess.requireAccess(secretKeyAccess)));
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused2) {
                    p5.j("Parsing EcdsaPrivateKey failed");
                    return null;
                }
            case 11:
                ParametersSerializer parametersSerializer3 = Ed25519ProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.ED25519_PUBLIC_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to Ed25519ProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.Ed25519PublicKey from3 = com.google.crypto.tink.proto.Ed25519PublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() == 0) {
                        return Ed25519PublicKey.create((Ed25519Parameters.Variant) Ed25519ProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType()), Bytes.copyFrom(from3.getKeyValue().toByteArray()), protoKeySerialization.getIdRequirementOrNull());
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused3) {
                    p5.j("Parsing Ed25519PublicKey failed");
                    return null;
                }
            case 13:
                ParametersSerializer parametersSerializer4 = Ed25519ProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.ED25519_PRIVATE_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to Ed25519ProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.Ed25519PrivateKey from4 = com.google.crypto.tink.proto.Ed25519PrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from4.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    com.google.crypto.tink.proto.Ed25519PublicKey publicKey2 = from4.getPublicKey();
                    if (publicKey2.getVersion() == 0) {
                        return Ed25519PrivateKey.create(Ed25519PublicKey.create((Ed25519Parameters.Variant) Ed25519ProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType()), Bytes.copyFrom(publicKey2.getKeyValue().toByteArray()), protoKeySerialization.getIdRequirementOrNull()), SecretBytes.copyFrom(from4.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)));
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused4) {
                    p5.j("Parsing Ed25519PrivateKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer5 = HkdfPrfProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.HkdfPrfKey")) {
                    jj1.h("Wrong type URL in call to HkdfPrfProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.HkdfPrfKey from5 = com.google.crypto.tink.proto.HkdfPrfKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from5.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    if (protoKeySerialization.getIdRequirementOrNull() == null) {
                        return HkdfPrfKey.builder().setParameters(HkdfPrfParameters.builder().setKeySizeBytes(from5.getKeyValue().size()).setHashType(HkdfPrfProtoSerialization.b(from5.getParams().getHash())).setSalt(Bytes.copyFrom(from5.getParams().getSalt().toByteArray())).build()).setKeyBytes(SecretBytes.copyFrom(from5.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).build();
                    }
                    throw new GeneralSecurityException("ID requirement must be null.");
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused5) {
                    p5.j("Parsing HkdfPrfKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 6:
                PrimitiveConstructor primitiveConstructor = Ed25519PrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(Ed25519Parameters.create(Ed25519Parameters.Variant.NO_PREFIX));
            case 7:
                PrimitiveConstructor primitiveConstructor2 = Ed25519PrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(Ed25519Parameters.create(Ed25519Parameters.Variant.TINK));
            case 21:
                PrimitiveConstructor primitiveConstructor3 = HkdfPrfKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HkdfPrfParameters.builder().setKeySizeBytes(32).setHashType(HkdfPrfParameters.HashType.SHA256).build());
            case 28:
                PrimitiveConstructor primitiveConstructor4 = HmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(64).setHashType(HmacParameters.HashType.SHA512).setVariant(HmacParameters.Variant.TINK).build());
            default:
                PrimitiveConstructor primitiveConstructor5 = HmacKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(HmacParameters.builder().setKeySizeBytes(64).setTagSizeBytes(32).setHashType(HmacParameters.HashType.SHA512).setVariant(HmacParameters.Variant.TINK).build());
        }
    }
}
