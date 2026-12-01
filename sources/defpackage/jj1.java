package defpackage;

import android.database.Cursor;
import android.util.Base64;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.scheduling.persistence.SQLiteEventStore;
import com.google.android.datatransport.runtime.util.PriorityMapping;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.proto.HashType;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.proto.RsaSsaPkcs1KeyFormat;
import com.google.crypto.tink.proto.RsaSsaPkcs1Params;
import com.google.crypto.tink.proto.RsaSsaPssKeyFormat;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1SignKeyManager;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.RsaSsaPssSignKeyManager;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.signature.internal.RsaSsaPkcs1ProtoSerialization;
import com.google.crypto.tink.signature.internal.RsaSsaPssProtoSerialization;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class jj1 implements ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, TinkBugException.ThrowingSupplier, zn1 {
    public final /* synthetic */ byte a;

    public /* synthetic */ jj1(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj, Object obj2, Object obj3, Throwable th) {
        StringBuilder sb = new StringBuilder();
        sb.append(obj);
        sb.append(obj2);
        sb.append(obj3);
        throw new IllegalStateException(sb.toString(), th);
    }

    public static /* synthetic */ void c(Object obj, String str) {
        throw new IllegalStateException(str + obj);
    }

    public static /* synthetic */ void g(Object obj, String str, Object obj2) {
        throw new IllegalArgumentException(str + obj + obj2);
    }

    public static /* synthetic */ void h(String str) {
        throw new IllegalArgumentException(str);
    }

    public static /* synthetic */ void i(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalStateException(str + obj + obj2 + obj3);
    }

    public static /* synthetic */ void j(String str, Object obj, Object obj2, Object obj3, Object obj4) {
        throw new IllegalArgumentException((str + obj + obj2 + obj3 + obj4).toString());
    }

    public static /* synthetic */ void k(String str, Object[] objArr) {
        throw new IllegalArgumentException(String.format(str, objArr));
    }

    public static /* synthetic */ void l(Object obj, String str, Object obj2) {
        throw new IllegalArgumentException((str + obj + obj2).toString());
    }

    @Override // defpackage.zn1
    public Object apply(Object obj) {
        Cursor cursor = (Cursor) obj;
        switch (this.a) {
            case 28:
                Encoding encoding = SQLiteEventStore.f;
                return Boolean.valueOf(cursor.getCount() > 0);
            default:
                Encoding encoding2 = SQLiteEventStore.f;
                ArrayList arrayList = new ArrayList();
                while (cursor.moveToNext()) {
                    TransportContext.Builder priority = TransportContext.builder().setBackendName(cursor.getString(1)).setPriority(PriorityMapping.valueOf(cursor.getInt(2)));
                    String string = cursor.getString(3);
                    arrayList.add(priority.setExtras(string == null ? null : Base64.decode(string, 0)).build());
                }
                return arrayList;
        }
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 10:
                RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKey = (RsaSsaPkcs1PublicKey) key;
                return ProtoKeySerialization.create(SignatureConfig.RSA_PKCS1_PUBLIC_KEY_TYPE_URL, RsaSsaPkcs1ProtoSerialization.c(rsaSsaPkcs1PublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, (OutputPrefixType) RsaSsaPkcs1ProtoSerialization.g.toProtoEnum(rsaSsaPkcs1PublicKey.getParameters().getVariant()), rsaSsaPkcs1PublicKey.getIdRequirementOrNull());
            case 12:
                RsaSsaPkcs1PrivateKey rsaSsaPkcs1PrivateKey = (RsaSsaPkcs1PrivateKey) key;
                ParametersSerializer parametersSerializer = RsaSsaPkcs1ProtoSerialization.a;
                SecretKeyAccess secretKeyAccessRequireAccess = SecretKeyAccess.requireAccess(secretKeyAccess);
                return ProtoKeySerialization.create(SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL, com.google.crypto.tink.proto.RsaSsaPkcs1PrivateKey.newBuilder().setVersion(0).setPublicKey(RsaSsaPkcs1ProtoSerialization.c(rsaSsaPkcs1PrivateKey.getPublicKey())).setD(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getPrivateExponent(), secretKeyAccessRequireAccess)).setP(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getPrimeP(), secretKeyAccessRequireAccess)).setQ(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getPrimeQ(), secretKeyAccessRequireAccess)).setDp(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getPrimeExponentP(), secretKeyAccessRequireAccess)).setDq(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getPrimeExponentQ(), secretKeyAccessRequireAccess)).setCrt(RsaSsaPkcs1ProtoSerialization.b(rsaSsaPkcs1PrivateKey.getCrtCoefficient(), secretKeyAccessRequireAccess)).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, (OutputPrefixType) RsaSsaPkcs1ProtoSerialization.g.toProtoEnum(rsaSsaPkcs1PrivateKey.getParameters().getVariant()), rsaSsaPkcs1PrivateKey.getIdRequirementOrNull());
            case 20:
                RsaSsaPssPublicKey rsaSsaPssPublicKey = (RsaSsaPssPublicKey) key;
                return ProtoKeySerialization.create(SignatureConfig.RSA_PSS_PUBLIC_KEY_TYPE_URL, RsaSsaPssProtoSerialization.d(rsaSsaPssPublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, (OutputPrefixType) RsaSsaPssProtoSerialization.g.toProtoEnum(rsaSsaPssPublicKey.getParameters().getVariant()), rsaSsaPssPublicKey.getIdRequirementOrNull());
            default:
                RsaSsaPssPrivateKey rsaSsaPssPrivateKey = (RsaSsaPssPrivateKey) key;
                ParametersSerializer parametersSerializer2 = RsaSsaPssProtoSerialization.a;
                SecretKeyAccess secretKeyAccessRequireAccess2 = SecretKeyAccess.requireAccess(secretKeyAccess);
                return ProtoKeySerialization.create(SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL, com.google.crypto.tink.proto.RsaSsaPssPrivateKey.newBuilder().setVersion(0).setPublicKey(RsaSsaPssProtoSerialization.d(rsaSsaPssPrivateKey.getPublicKey())).setD(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getPrivateExponent(), secretKeyAccessRequireAccess2)).setP(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getPrimeP(), secretKeyAccessRequireAccess2)).setQ(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getPrimeQ(), secretKeyAccessRequireAccess2)).setDp(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getPrimeExponentP(), secretKeyAccessRequireAccess2)).setDq(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getPrimeExponentQ(), secretKeyAccessRequireAccess2)).setCrt(RsaSsaPssProtoSerialization.b(rsaSsaPssPrivateKey.getCrtCoefficient(), secretKeyAccessRequireAccess2)).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, (OutputPrefixType) RsaSsaPssProtoSerialization.g.toProtoEnum(rsaSsaPssPrivateKey.a.getParameters().getVariant()), rsaSsaPssPrivateKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 9:
                ParametersSerializer parametersSerializer = RsaSsaPkcs1ProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL)) {
                    h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to RsaSsaPkcs1ProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    RsaSsaPkcs1KeyFormat from = RsaSsaPkcs1KeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    return RsaSsaPkcs1Parameters.builder().setHashType((RsaSsaPkcs1Parameters.HashType) RsaSsaPkcs1ProtoSerialization.h.fromProtoEnum(from.getParams().getHashType())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getPublicExponent().toByteArray())).setModulusSizeBits(from.getModulusSizeInBits()).setVariant((RsaSsaPkcs1Parameters.Variant) RsaSsaPkcs1ProtoSerialization.g.fromProtoEnum(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing RsaSsaPkcs1Parameters failed: ", e);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer2 = RsaSsaPssProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL)) {
                    h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to RsaSsaPssProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    RsaSsaPssKeyFormat from2 = RsaSsaPssKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    RsaSsaPssParameters.Builder builder = RsaSsaPssParameters.builder();
                    EnumTypeProtoConverter enumTypeProtoConverter = RsaSsaPssProtoSerialization.h;
                    return builder.setSigHashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter.fromProtoEnum(from2.getParams().getSigHash())).setMgf1HashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter.fromProtoEnum(from2.getParams().getMgf1Hash())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from2.getPublicExponent().toByteArray())).setModulusSizeBits(from2.getModulusSizeInBits()).setSaltLengthBytes(from2.getParams().getSaltLength()).setVariant((RsaSsaPssParameters.Variant) RsaSsaPssProtoSerialization.g.fromProtoEnum(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing RsaSsaPssParameters failed: ", e2);
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 8:
                RsaSsaPkcs1Parameters rsaSsaPkcs1Parameters = (RsaSsaPkcs1Parameters) parameters;
                ParametersSerializer parametersSerializer = RsaSsaPkcs1ProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL).setValue(RsaSsaPkcs1KeyFormat.newBuilder().setParams(RsaSsaPkcs1Params.newBuilder().setHashType((HashType) RsaSsaPkcs1ProtoSerialization.h.toProtoEnum(rsaSsaPkcs1Parameters.getHashType())).build()).setModulusSizeInBits(rsaSsaPkcs1Parameters.getModulusSizeBits()).setPublicExponent(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPkcs1Parameters.getPublicExponent()))).build().toByteString()).setOutputPrefixType((OutputPrefixType) RsaSsaPkcs1ProtoSerialization.g.toProtoEnum(rsaSsaPkcs1Parameters.getVariant())).build());
            default:
                RsaSsaPssParameters rsaSsaPssParameters = (RsaSsaPssParameters) parameters;
                ParametersSerializer parametersSerializer2 = RsaSsaPssProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL).setValue(RsaSsaPssKeyFormat.newBuilder().setParams(RsaSsaPssProtoSerialization.c(rsaSsaPssParameters)).setModulusSizeInBits(rsaSsaPssParameters.getModulusSizeBits()).setPublicExponent(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytes(rsaSsaPssParameters.getPublicExponent()))).build().toByteString()).setOutputPrefixType((OutputPrefixType) RsaSsaPssProtoSerialization.g.toProtoEnum(rsaSsaPssParameters.getVariant())).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 11:
                ParametersSerializer parametersSerializer = RsaSsaPkcs1ProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.RSA_PKCS1_PUBLIC_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to RsaSsaPkcs1ProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey from = com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    BigInteger bigIntegerFromUnsignedBigEndianBytes = BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getN().toByteArray());
                    return RsaSsaPkcs1PublicKey.builder().setParameters(RsaSsaPkcs1Parameters.builder().setHashType((RsaSsaPkcs1Parameters.HashType) RsaSsaPkcs1ProtoSerialization.h.fromProtoEnum(from.getParams().getHashType())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getE().toByteArray())).setModulusSizeBits(bigIntegerFromUnsignedBigEndianBytes.bitLength()).setVariant((RsaSsaPkcs1Parameters.Variant) RsaSsaPkcs1ProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType())).build()).setModulus(bigIntegerFromUnsignedBigEndianBytes).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused) {
                    p5.j("Parsing RsaSsaPkcs1PublicKey failed");
                    return null;
                }
            case 13:
                ParametersSerializer parametersSerializer2 = RsaSsaPkcs1ProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.RSA_PKCS1_PRIVATE_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to RsaSsaPkcs1ProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.RsaSsaPkcs1PrivateKey from2 = com.google.crypto.tink.proto.RsaSsaPkcs1PrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    com.google.crypto.tink.proto.RsaSsaPkcs1PublicKey publicKey = from2.getPublicKey();
                    if (publicKey.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    BigInteger bigIntegerFromUnsignedBigEndianBytes2 = BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getN().toByteArray());
                    RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKeyBuild = RsaSsaPkcs1PublicKey.builder().setParameters(RsaSsaPkcs1Parameters.builder().setHashType((RsaSsaPkcs1Parameters.HashType) RsaSsaPkcs1ProtoSerialization.h.fromProtoEnum(publicKey.getParams().getHashType())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getE().toByteArray())).setModulusSizeBits(bigIntegerFromUnsignedBigEndianBytes2.bitLength()).setVariant((RsaSsaPkcs1Parameters.Variant) RsaSsaPkcs1ProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType())).build()).setModulus(bigIntegerFromUnsignedBigEndianBytes2).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                    SecretKeyAccess secretKeyAccessRequireAccess = SecretKeyAccess.requireAccess(secretKeyAccess);
                    return RsaSsaPkcs1PrivateKey.builder().setPublicKey(rsaSsaPkcs1PublicKeyBuild).setPrimes(RsaSsaPkcs1ProtoSerialization.a(from2.getP(), secretKeyAccessRequireAccess), RsaSsaPkcs1ProtoSerialization.a(from2.getQ(), secretKeyAccessRequireAccess)).setPrivateExponent(RsaSsaPkcs1ProtoSerialization.a(from2.getD(), secretKeyAccessRequireAccess)).setPrimeExponents(RsaSsaPkcs1ProtoSerialization.a(from2.getDp(), secretKeyAccessRequireAccess), RsaSsaPkcs1ProtoSerialization.a(from2.getDq(), secretKeyAccessRequireAccess)).setCrtCoefficient(RsaSsaPkcs1ProtoSerialization.a(from2.getCrt(), secretKeyAccessRequireAccess)).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused2) {
                    p5.j("Parsing RsaSsaPkcs1PrivateKey failed");
                    return null;
                }
            case 21:
                ParametersSerializer parametersSerializer3 = RsaSsaPssProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.RSA_PSS_PUBLIC_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to RsaSsaPssProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.RsaSsaPssPublicKey from3 = com.google.crypto.tink.proto.RsaSsaPssPublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    BigInteger bigIntegerFromUnsignedBigEndianBytes3 = BigIntegerEncoding.fromUnsignedBigEndianBytes(from3.getN().toByteArray());
                    int iBitLength = bigIntegerFromUnsignedBigEndianBytes3.bitLength();
                    RsaSsaPssParameters.Builder builder = RsaSsaPssParameters.builder();
                    EnumTypeProtoConverter enumTypeProtoConverter = RsaSsaPssProtoSerialization.h;
                    return RsaSsaPssPublicKey.builder().setParameters(builder.setSigHashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter.fromProtoEnum(from3.getParams().getSigHash())).setMgf1HashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter.fromProtoEnum(from3.getParams().getMgf1Hash())).setPublicExponent(BigIntegerEncoding.fromUnsignedBigEndianBytes(from3.getE().toByteArray())).setModulusSizeBits(iBitLength).setSaltLengthBytes(from3.getParams().getSaltLength()).setVariant((RsaSsaPssParameters.Variant) RsaSsaPssProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType())).build()).setModulus(bigIntegerFromUnsignedBigEndianBytes3).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused3) {
                    p5.j("Parsing RsaSsaPssPublicKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer4 = RsaSsaPssProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.RSA_PSS_PRIVATE_KEY_TYPE_URL)) {
                    cs.a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to RsaSsaPssProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.RsaSsaPssPrivateKey from4 = com.google.crypto.tink.proto.RsaSsaPssPrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from4.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    com.google.crypto.tink.proto.RsaSsaPssPublicKey publicKey2 = from4.getPublicKey();
                    if (publicKey2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    BigInteger bigIntegerFromUnsignedBigEndianBytes4 = BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey2.getN().toByteArray());
                    int iBitLength2 = bigIntegerFromUnsignedBigEndianBytes4.bitLength();
                    BigInteger bigIntegerFromUnsignedBigEndianBytes5 = BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey2.getE().toByteArray());
                    RsaSsaPssParameters.Builder builder2 = RsaSsaPssParameters.builder();
                    EnumTypeProtoConverter enumTypeProtoConverter2 = RsaSsaPssProtoSerialization.h;
                    RsaSsaPssPublicKey rsaSsaPssPublicKeyBuild = RsaSsaPssPublicKey.builder().setParameters(builder2.setSigHashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter2.fromProtoEnum(publicKey2.getParams().getSigHash())).setMgf1HashType((RsaSsaPssParameters.HashType) enumTypeProtoConverter2.fromProtoEnum(publicKey2.getParams().getMgf1Hash())).setPublicExponent(bigIntegerFromUnsignedBigEndianBytes5).setModulusSizeBits(iBitLength2).setSaltLengthBytes(publicKey2.getParams().getSaltLength()).setVariant((RsaSsaPssParameters.Variant) RsaSsaPssProtoSerialization.g.fromProtoEnum(protoKeySerialization.getOutputPrefixType())).build()).setModulus(bigIntegerFromUnsignedBigEndianBytes4).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                    SecretKeyAccess secretKeyAccessRequireAccess2 = SecretKeyAccess.requireAccess(secretKeyAccess);
                    return RsaSsaPssPrivateKey.builder().setPublicKey(rsaSsaPssPublicKeyBuild).setPrimes(RsaSsaPssProtoSerialization.a(from4.getP(), secretKeyAccessRequireAccess2), RsaSsaPssProtoSerialization.a(from4.getQ(), secretKeyAccessRequireAccess2)).setPrivateExponent(RsaSsaPssProtoSerialization.a(from4.getD(), secretKeyAccessRequireAccess2)).setPrimeExponents(RsaSsaPssProtoSerialization.a(from4.getDp(), secretKeyAccessRequireAccess2), RsaSsaPssProtoSerialization.a(from4.getDq(), secretKeyAccessRequireAccess2)).setCrtCoefficient(RsaSsaPssProtoSerialization.a(from4.getCrt(), secretKeyAccessRequireAccess2)).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused4) {
                    p5.j("Parsing RsaSsaPssPrivateKey failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 14:
                PrimitiveConstructor primitiveConstructor = RsaSsaPkcs1SignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(RsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(RsaSsaPkcs1Parameters.F4).setHashType(RsaSsaPkcs1Parameters.HashType.SHA256).setVariant(RsaSsaPkcs1Parameters.Variant.NO_PREFIX).build());
            case 15:
                PrimitiveConstructor primitiveConstructor2 = RsaSsaPkcs1SignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(RsaSsaPkcs1Parameters.builder().setModulusSizeBits(4096).setPublicExponent(RsaSsaPkcs1Parameters.F4).setHashType(RsaSsaPkcs1Parameters.HashType.SHA512).setVariant(RsaSsaPkcs1Parameters.Variant.NO_PREFIX).build());
            case 16:
                PrimitiveConstructor primitiveConstructor3 = RsaSsaPkcs1SignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(RsaSsaPkcs1Parameters.builder().setModulusSizeBits(4096).setPublicExponent(RsaSsaPkcs1Parameters.F4).setHashType(RsaSsaPkcs1Parameters.HashType.SHA512).setVariant(RsaSsaPkcs1Parameters.Variant.TINK).build());
            case 17:
                PrimitiveConstructor primitiveConstructor4 = RsaSsaPkcs1SignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(RsaSsaPkcs1Parameters.builder().setModulusSizeBits(3072).setPublicExponent(RsaSsaPkcs1Parameters.F4).setHashType(RsaSsaPkcs1Parameters.HashType.SHA256).setVariant(RsaSsaPkcs1Parameters.Variant.TINK).build());
            case 18:
            case 19:
            case 20:
            case 21:
            case 22:
            case 23:
            default:
                PrimitiveConstructor primitiveConstructor5 = RsaSsaPssSignKeyManager.a;
                RsaSsaPssParameters.Builder builder = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType = RsaSsaPssParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(builder.setSigHashType(hashType).setMgf1HashType(hashType).setSaltLengthBytes(32).setModulusSizeBits(3072).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.TINK).build());
            case 24:
                PrimitiveConstructor primitiveConstructor6 = RsaSsaPssSignKeyManager.a;
                RsaSsaPssParameters.Builder builder2 = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType2 = RsaSsaPssParameters.HashType.SHA512;
                return com.google.crypto.tink.KeyTemplate.createFrom(builder2.setSigHashType(hashType2).setMgf1HashType(hashType2).setSaltLengthBytes(64).setModulusSizeBits(4096).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.TINK).build());
            case 25:
                PrimitiveConstructor primitiveConstructor7 = RsaSsaPssSignKeyManager.a;
                RsaSsaPssParameters.Builder builder3 = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType3 = RsaSsaPssParameters.HashType.SHA256;
                return com.google.crypto.tink.KeyTemplate.createFrom(builder3.setSigHashType(hashType3).setMgf1HashType(hashType3).setSaltLengthBytes(32).setModulusSizeBits(3072).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.NO_PREFIX).build());
            case 26:
                PrimitiveConstructor primitiveConstructor8 = RsaSsaPssSignKeyManager.a;
                RsaSsaPssParameters.Builder builder4 = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType4 = RsaSsaPssParameters.HashType.SHA512;
                return com.google.crypto.tink.KeyTemplate.createFrom(builder4.setSigHashType(hashType4).setMgf1HashType(hashType4).setSaltLengthBytes(64).setModulusSizeBits(4096).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.NO_PREFIX).build());
        }
    }
}
