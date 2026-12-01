package defpackage;

import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.TinkProtoParametersFormat;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.MutableSerializationRegistry;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationKey;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationParameters;
import com.google.crypto.tink.keyderivation.internal.PrfBasedKeyDeriver;
import com.google.crypto.tink.prf.PrfKey;
import com.google.crypto.tink.prf.PrfParameters;
import com.google.crypto.tink.prf.internal.LegacyFullPrf;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.proto.OutputPrefixType;
import com.google.crypto.tink.proto.PrfBasedDeriverKey;
import com.google.crypto.tink.proto.PrfBasedDeriverKeyFormat;
import com.google.crypto.tink.proto.PrfBasedDeriverParams;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.PredefinedSignatureParameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.internal.LegacyFullSign;
import com.google.crypto.tink.signature.internal.LegacyFullVerify;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingParameters;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import com.google.crypto.tink.streamingaead.PredefinedStreamingAeadParameters;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class oc1 implements TinkBugException.ThrowingSupplier, PrimitiveConstructor.PrimitiveConstructionFunction, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction {
    public final /* synthetic */ byte a;

    public /* synthetic */ oc1(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj, String str) {
        throw new IllegalStateException((str + obj).toString());
    }

    public static /* synthetic */ void g(String str, Throwable th) {
        throw new RuntimeException(str, th);
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        PrfBasedKeyDerivationKey prfBasedKeyDerivationKey = (PrfBasedKeyDerivationKey) key;
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) MutableSerializationRegistry.globalInstance().serializeKey(prfBasedKeyDerivationKey.getPrfKey(), ProtoKeySerialization.class, secretKeyAccess);
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) MutableSerializationRegistry.globalInstance().serializeParameters(prfBasedKeyDerivationKey.getParameters().getDerivedKeyParameters(), ProtoParametersSerialization.class);
        return ProtoKeySerialization.create("type.googleapis.com/google.crypto.tink.PrfBasedDeriverKey", PrfBasedDeriverKey.newBuilder().setPrfKey(KeyData.newBuilder().setValue(protoKeySerialization.getValue()).setTypeUrl(protoKeySerialization.getTypeUrl()).setKeyMaterialType(protoKeySerialization.getKeyMaterialType())).setParams(PrfBasedDeriverParams.newBuilder().setDerivedKeyTemplate(protoParametersSerialization.getKeyTemplate())).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, protoParametersSerialization.getKeyTemplate().getOutputPrefixType(), prfBasedKeyDerivationKey.getIdRequirementOrNull());
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        switch (this.a) {
            case 20:
                return PrfBasedKeyDeriver.create((PrfBasedKeyDerivationKey) key);
            case 25:
                return LegacyFullPrf.create((LegacyProtoKey) key);
            case 26:
                return LegacyFullSign.create((LegacyProtoKey) key);
            default:
                return LegacyFullVerify.create((LegacyProtoKey) key);
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        if (!b2.y(protoParametersSerialization, "type.googleapis.com/google.crypto.tink.PrfBasedDeriverKey")) {
            jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to PrfBasedKeyDerivationKeyProtoSerialization.parseParameters: ")));
            return null;
        }
        try {
            PrfBasedDeriverKeyFormat from = PrfBasedDeriverKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
            Parameters parameters = TinkProtoParametersFormat.parse(from.getParams().getDerivedKeyTemplate().toByteArray());
            Parameters parameters2 = TinkProtoParametersFormat.parse(from.getPrfKeyTemplate().toByteArray());
            if (!(parameters2 instanceof PrfParameters)) {
                p5.j("Non-PRF parameters stored in the field prf_key_template");
                return null;
            }
            if (protoParametersSerialization.getKeyTemplate().getOutputPrefixType() == from.getParams().getDerivedKeyTemplate().getOutputPrefixType()) {
                return PrfBasedKeyDerivationParameters.builder().setPrfParameters((PrfParameters) parameters2).setDerivedKeyParameters(parameters).build();
            }
            my1.i(from, "Output-Prefix mismatch in parameters while parsing ");
            return null;
        } catch (InvalidProtocolBufferException e) {
            kq0.m("Parsing PrfBasedDeriverKeyFormat failed: ", e);
            return null;
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) throws GeneralSecurityException {
        PrfBasedKeyDerivationParameters prfBasedKeyDerivationParameters = (PrfBasedKeyDerivationParameters) parameters;
        try {
            KeyTemplate from = KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(prfBasedKeyDerivationParameters.getPrfParameters()), ExtensionRegistryLite.getEmptyRegistry());
            KeyTemplate from2 = KeyTemplate.parseFrom(TinkProtoParametersFormat.serialize(prfBasedKeyDerivationParameters.getDerivedKeyParameters()), ExtensionRegistryLite.getEmptyRegistry());
            return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl("type.googleapis.com/google.crypto.tink.PrfBasedDeriverKey").setValue(PrfBasedDeriverKeyFormat.newBuilder().setPrfKeyTemplate(from).setParams(PrfBasedDeriverParams.newBuilder().setDerivedKeyTemplate(from2)).build().toByteString()).setOutputPrefixType(from2.getOutputPrefixType()).build());
        } catch (InvalidProtocolBufferException e) {
            kq0.m("Serializing PrfBasedKeyDerivationParameters failed: ", e);
            return null;
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        if (!protoKeySerialization.getTypeUrl().equals("type.googleapis.com/google.crypto.tink.PrfBasedDeriverKey")) {
            jj1.h("Wrong type URL in call to PrfBasedKeyDerivationKey.parseKey");
            return null;
        }
        try {
            PrfBasedDeriverKey from = PrfBasedDeriverKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
            Key key = MutableSerializationRegistry.globalInstance().parseKey(ProtoKeySerialization.create(from.getPrfKey().getTypeUrl(), from.getPrfKey().getValue(), from.getPrfKey().getKeyMaterialType(), OutputPrefixType.RAW, null), secretKeyAccess);
            if (!(key instanceof PrfKey)) {
                throw new GeneralSecurityException("Non-PRF key stored in the field prf_key");
            }
            PrfKey prfKey = (PrfKey) key;
            ProtoParametersSerialization protoParametersSerializationCheckedCreate = ProtoParametersSerialization.checkedCreate(from.getParams().getDerivedKeyTemplate());
            PrfBasedKeyDerivationParameters prfBasedKeyDerivationParametersBuild = PrfBasedKeyDerivationParameters.builder().setDerivedKeyParameters(MutableSerializationRegistry.globalInstance().parseParameters(protoParametersSerializationCheckedCreate)).setPrfParameters(prfKey.getParameters()).build();
            if (protoKeySerialization.getOutputPrefixType() == protoParametersSerializationCheckedCreate.getKeyTemplate().getOutputPrefixType()) {
                return PrfBasedKeyDerivationKey.create(prfBasedKeyDerivationParametersBuild, prfKey, protoKeySerialization.getIdRequirementOrNull());
            }
            throw new GeneralSecurityException("Output-Prefix mismatch in parameters while parsing PrfBasedKeyDerivationKey with parameters " + prfBasedKeyDerivationParametersBuild);
        } catch (InvalidProtocolBufferException unused) {
            p5.j("Parsing HmacKey failed");
            return null;
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 0:
                EcdsaParameters ecdsaParameters = PredefinedSignatureParameters.ECDSA_P256;
                return Ed25519Parameters.create(Ed25519Parameters.Variant.TINK);
            case 1:
                EcdsaParameters ecdsaParameters2 = PredefinedSignatureParameters.ECDSA_P256;
                return Ed25519Parameters.create(Ed25519Parameters.Variant.NO_PREFIX);
            case 2:
                EcdsaParameters ecdsaParameters3 = PredefinedSignatureParameters.ECDSA_P256;
                return RsaSsaPkcs1Parameters.builder().setHashType(RsaSsaPkcs1Parameters.HashType.SHA256).setModulusSizeBits(3072).setPublicExponent(RsaSsaPkcs1Parameters.F4).setVariant(RsaSsaPkcs1Parameters.Variant.TINK).build();
            case 3:
                EcdsaParameters ecdsaParameters4 = PredefinedSignatureParameters.ECDSA_P256;
                return RsaSsaPkcs1Parameters.builder().setHashType(RsaSsaPkcs1Parameters.HashType.SHA256).setModulusSizeBits(3072).setPublicExponent(RsaSsaPkcs1Parameters.F4).setVariant(RsaSsaPkcs1Parameters.Variant.NO_PREFIX).build();
            case 4:
                EcdsaParameters ecdsaParameters5 = PredefinedSignatureParameters.ECDSA_P256;
                return RsaSsaPkcs1Parameters.builder().setHashType(RsaSsaPkcs1Parameters.HashType.SHA512).setModulusSizeBits(4096).setPublicExponent(RsaSsaPkcs1Parameters.F4).setVariant(RsaSsaPkcs1Parameters.Variant.TINK).build();
            case 5:
                EcdsaParameters ecdsaParameters6 = PredefinedSignatureParameters.ECDSA_P256;
                RsaSsaPssParameters.Builder builder = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType = RsaSsaPssParameters.HashType.SHA256;
                return builder.setSigHashType(hashType).setMgf1HashType(hashType).setSaltLengthBytes(32).setModulusSizeBits(3072).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.TINK).build();
            case 6:
                EcdsaParameters ecdsaParameters7 = PredefinedSignatureParameters.ECDSA_P256;
                RsaSsaPssParameters.Builder builder2 = RsaSsaPssParameters.builder();
                RsaSsaPssParameters.HashType hashType2 = RsaSsaPssParameters.HashType.SHA512;
                return builder2.setSigHashType(hashType2).setMgf1HashType(hashType2).setSaltLengthBytes(64).setModulusSizeBits(4096).setPublicExponent(RsaSsaPssParameters.F4).setVariant(RsaSsaPssParameters.Variant.TINK).build();
            case 7:
                EcdsaParameters ecdsaParameters8 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA512).setCurveType(EcdsaParameters.CurveType.NIST_P384).setSignatureEncoding(EcdsaParameters.SignatureEncoding.DER).setVariant(EcdsaParameters.Variant.TINK).build();
            case 8:
                EcdsaParameters ecdsaParameters9 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setHashType(EcdsaParameters.HashType.SHA512).setCurveType(EcdsaParameters.CurveType.NIST_P521).setSignatureEncoding(EcdsaParameters.SignatureEncoding.DER).setVariant(EcdsaParameters.Variant.TINK).build();
            case 9:
                EcdsaParameters ecdsaParameters10 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setCurveType(EcdsaParameters.CurveType.NIST_P256).setHashType(EcdsaParameters.HashType.SHA256).setVariant(EcdsaParameters.Variant.TINK).build();
            case 10:
                EcdsaParameters ecdsaParameters11 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setCurveType(EcdsaParameters.CurveType.NIST_P384).setHashType(EcdsaParameters.HashType.SHA512).setVariant(EcdsaParameters.Variant.TINK).build();
            case 11:
                EcdsaParameters ecdsaParameters12 = PredefinedSignatureParameters.ECDSA_P256;
                return EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setCurveType(EcdsaParameters.CurveType.NIST_P256).setHashType(EcdsaParameters.HashType.SHA256).setVariant(EcdsaParameters.Variant.NO_PREFIX).build();
            case 12:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(16).setDerivedKeySizeBytes(16);
                AesCtrHmacStreamingParameters.HashType hashType3 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return derivedKeySizeBytes.setHkdfHashType(hashType3).setHmacHashType(hashType3).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(4096).build();
            case 13:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters2 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes2 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(16).setDerivedKeySizeBytes(16);
                AesCtrHmacStreamingParameters.HashType hashType4 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return derivedKeySizeBytes2.setHkdfHashType(hashType4).setHmacHashType(hashType4).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build();
            case 14:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters3 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes3 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(32).setDerivedKeySizeBytes(32);
                AesCtrHmacStreamingParameters.HashType hashType5 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return derivedKeySizeBytes3.setHkdfHashType(hashType5).setHmacHashType(hashType5).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(4096).build();
            case 15:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters4 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                AesCtrHmacStreamingParameters.Builder derivedKeySizeBytes4 = AesCtrHmacStreamingParameters.builder().setKeySizeBytes(32).setDerivedKeySizeBytes(32);
                AesCtrHmacStreamingParameters.HashType hashType6 = AesCtrHmacStreamingParameters.HashType.SHA256;
                return derivedKeySizeBytes4.setHkdfHashType(hashType6).setHmacHashType(hashType6).setHmacTagSizeBytes(32).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build();
            case 16:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters5 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                return AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(16).setDerivedAesGcmKeySizeBytes(16).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).setCiphertextSegmentSizeBytes(4096).build();
            case 17:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters6 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                return AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(16).setDerivedAesGcmKeySizeBytes(16).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build();
            case 18:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters7 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                return AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(32).setDerivedAesGcmKeySizeBytes(32).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).setCiphertextSegmentSizeBytes(4096).build();
            default:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters8 = PredefinedStreamingAeadParameters.AES128_CTR_HMAC_SHA256_4KB;
                return AesGcmHkdfStreamingParameters.builder().setKeySizeBytes(32).setDerivedAesGcmKeySizeBytes(32).setHkdfHashType(AesGcmHkdfStreamingParameters.HashType.SHA256).setCiphertextSegmentSizeBytes(AccessibilityNodeInfoCompat.ACTION_DISMISS).build();
        }
    }
}
