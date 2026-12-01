package defpackage;

import androidx.car.app.CarContext;
import androidx.car.app.HostCall;
import androidx.car.app.IAppHost;
import androidx.car.app.ICarHost;
import androidx.fragment.app.Fragment;
import com.google.android.datatransport.runtime.logging.Logging;
import com.google.android.datatransport.runtime.retries.RetryStrategy;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AeadConfig;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.aead.AesGcmSivParameters;
import com.google.crypto.tink.aead.ChaCha20Poly1305Key;
import com.google.crypto.tink.aead.ChaCha20Poly1305KeyManager;
import com.google.crypto.tink.aead.ChaCha20Poly1305Parameters;
import com.google.crypto.tink.aead.internal.AesGcmSivProtoSerialization;
import com.google.crypto.tink.aead.internal.ChaCha20Poly1305Jce;
import com.google.crypto.tink.aead.internal.ChaCha20Poly1305ProtoSerialization;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.daead.AesSivKeyManager;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.daead.DeterministicAeadConfig;
import com.google.crypto.tink.daead.internal.AesSivProtoSerialization;
import com.google.crypto.tink.internal.KeyParser;
import com.google.crypto.tink.internal.KeySerializer;
import com.google.crypto.tink.internal.ParametersParser;
import com.google.crypto.tink.internal.ParametersSerializer;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
import com.google.crypto.tink.internal.ProtoParametersSerialization;
import com.google.crypto.tink.internal.Serialization;
import com.google.crypto.tink.internal.TinkBugException;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.internal.ChunkedHmacImpl;
import com.google.crypto.tink.proto.AesSivKeyFormat;
import com.google.crypto.tink.proto.ChaCha20Poly1305KeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.internal.RsaSsaPssSignConscrypt;
import com.google.crypto.tink.signature.internal.RsaSsaPssVerifyConscrypt;
import com.google.crypto.tink.subtle.AesSiv;
import com.google.crypto.tink.subtle.ChaCha20Poly1305;
import com.google.crypto.tink.subtle.PrfMac;
import com.google.crypto.tink.util.SecretBytes;
import java.net.URL;
import java.security.GeneralSecurityException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class p5 implements KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, PrimitiveConstructor.PrimitiveConstructionFunction, TinkBugException.ThrowingSupplier, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, HostCall, RetryStrategy {
    public final /* synthetic */ byte a;

    public /* synthetic */ p5(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void g() {
        throw new IllegalArgumentException();
    }

    public static /* synthetic */ void h(Fragment fragment, String str) {
        throw new IllegalStateException(str + ((Object) fragment.toString()) + ((Object) " is already attached to a FragmentManager."));
    }

    public static /* synthetic */ void i(Object obj) {
        throw new IllegalArgumentException(obj.toString());
    }

    public static /* synthetic */ void j(String str) throws GeneralSecurityException {
        throw new GeneralSecurityException(str);
    }

    public static /* synthetic */ void k(String str, float f, Object obj, float f2) {
        throw new IllegalStateException(str + f + obj + f2 + ((Object) ")"));
    }

    public static /* synthetic */ void l(String str, Object obj, Object obj2, Object obj3, Object obj4) {
        throw new IllegalArgumentException(str + obj + obj2 + obj3 + obj4);
    }

    @Override // com.google.android.datatransport.runtime.retries.RetryStrategy
    public pk a(Object obj, Object obj2) {
        pk pkVar = (pk) obj;
        qk qkVar = (qk) obj2;
        URL url = qkVar.b;
        if (url == null) {
            return null;
        }
        Logging.d("CctTransportBackend", "Following redirect to: %s", url);
        return new pk(qkVar.b, pkVar.b, pkVar.d, pkVar.c);
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 0:
                AesGcmSivKey aesGcmSivKey = (AesGcmSivKey) key;
                ParametersSerializer parametersSerializer = AesGcmSivProtoSerialization.a;
                return ProtoKeySerialization.create(AeadConfig.AES_GCM_SIV_TYPE_URL, com.google.crypto.tink.proto.AesGcmSivKey.newBuilder().setKeyValue(ByteString.copyFrom(aesGcmSivKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesGcmSivProtoSerialization.a(aesGcmSivKey.getParameters().getVariant()), aesGcmSivKey.getIdRequirementOrNull());
            case 7:
                AesSivKey aesSivKey = (AesSivKey) key;
                ParametersSerializer parametersSerializer2 = AesSivProtoSerialization.a;
                return ProtoKeySerialization.create(DeterministicAeadConfig.AES_SIV_TYPE_URL, com.google.crypto.tink.proto.AesSivKey.newBuilder().setKeyValue(ByteString.copyFrom(aesSivKey.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, AesSivProtoSerialization.a(aesSivKey.getParameters().getVariant()), aesSivKey.getIdRequirementOrNull());
            default:
                ChaCha20Poly1305Key chaCha20Poly1305Key = (ChaCha20Poly1305Key) key;
                ParametersSerializer parametersSerializer3 = ChaCha20Poly1305ProtoSerialization.a;
                return ProtoKeySerialization.create(AeadConfig.CHACHA20_POLY1305_TYPE_URL, com.google.crypto.tink.proto.ChaCha20Poly1305Key.newBuilder().setKeyValue(ByteString.copyFrom(chaCha20Poly1305Key.getKeyBytes().toByteArray(SecretKeyAccess.requireAccess(secretKeyAccess)))).build().toByteString(), KeyData.KeyMaterialType.SYMMETRIC, ChaCha20Poly1305ProtoSerialization.a(chaCha20Poly1305Key.getParameters().getVariant()), chaCha20Poly1305Key.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) throws GeneralSecurityException {
        switch (this.a) {
            case 2:
                AesSivKey aesSivKey = (AesSivKey) key;
                PrimitiveConstructor primitiveConstructor = AesSivKeyManager.a;
                AesSivKeyManager.a(aesSivKey.getParameters());
                return AesSiv.create(aesSivKey);
            case 20:
                ChaCha20Poly1305Key chaCha20Poly1305Key = (ChaCha20Poly1305Key) key;
                PrimitiveConstructor primitiveConstructor2 = ChaCha20Poly1305KeyManager.a;
                return ChaCha20Poly1305Jce.isSupported() ? ChaCha20Poly1305Jce.create(chaCha20Poly1305Key) : ChaCha20Poly1305.create(chaCha20Poly1305Key);
            case 26:
                return PrfMac.create((HmacKey) key);
            case 27:
                RsaSsaPssPrivateKey rsaSsaPssPrivateKey = (RsaSsaPssPrivateKey) key;
                if (rsaSsaPssPrivateKey.a.getParameters().getModulusSizeBits() == 2048 || rsaSsaPssPrivateKey.a.getParameters().getModulusSizeBits() == 3072) {
                    return RsaSsaPssSignConscrypt.create(rsaSsaPssPrivateKey);
                }
                j("Cannot create FIPS-compliant PublicKeySign: wrong RsaSsaPss key modulus size");
                return null;
            case 28:
                RsaSsaPssPublicKey rsaSsaPssPublicKey = (RsaSsaPssPublicKey) key;
                if (rsaSsaPssPublicKey.getParameters().getModulusSizeBits() == 2048 || rsaSsaPssPublicKey.getParameters().getModulusSizeBits() == 3072) {
                    return RsaSsaPssVerifyConscrypt.create(rsaSsaPssPublicKey);
                }
                j("Cannot create FIPS-compliant PublicKeyVerify: wrong RsaSsaPss key modulus size");
                return null;
            default:
                return new ChunkedHmacImpl((HmacKey) key);
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        switch (this.a) {
            case 6:
                ParametersSerializer parametersSerializer = AesSivProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, DeterministicAeadConfig.AES_SIV_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to AesSivParameters.parseParameters: ")));
                    return null;
                }
                try {
                    AesSivKeyFormat from = AesSivKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() == 0) {
                        return AesSivParameters.builder().setKeySizeBytes(from.getKeySize()).setVariant(AesSivProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException e) {
                    kq0.m("Parsing AesSivParameters failed: ", e);
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer2 = ChaCha20Poly1305ProtoSerialization.a;
                if (!b2.y(protoParametersSerialization, AeadConfig.CHACHA20_POLY1305_TYPE_URL)) {
                    jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to ChaCha20Poly1305ProtoSerialization.parseParameters: ")));
                    return null;
                }
                try {
                    ChaCha20Poly1305KeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    return ChaCha20Poly1305Parameters.create(ChaCha20Poly1305ProtoSerialization.b(protoParametersSerialization.getKeyTemplate().getOutputPrefixType()));
                } catch (InvalidProtocolBufferException e2) {
                    kq0.m("Parsing ChaCha20Poly1305Parameters failed: ", e2);
                    return null;
                }
        }
    }

    @Override // androidx.car.app.HostCall
    public Object dispatch(Object obj) {
        switch (this.a) {
            case 9:
                ((IAppHost) obj).invalidate();
                break;
            default:
                String str = CarContext.APP_SERVICE;
                ((ICarHost) obj).finish();
                break;
        }
        return null;
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        switch (this.a) {
            case 5:
                AesSivParameters aesSivParameters = (AesSivParameters) parameters;
                ParametersSerializer parametersSerializer = AesSivProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(DeterministicAeadConfig.AES_SIV_TYPE_URL).setValue(AesSivKeyFormat.newBuilder().setKeySize(aesSivParameters.getKeySizeBytes()).build().toByteString()).setOutputPrefixType(AesSivProtoSerialization.a(aesSivParameters.getVariant())).build());
            default:
                ParametersSerializer parametersSerializer2 = ChaCha20Poly1305ProtoSerialization.a;
                return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(AeadConfig.CHACHA20_POLY1305_TYPE_URL).setValue(ChaCha20Poly1305KeyFormat.getDefaultInstance().toByteString()).setOutputPrefixType(ChaCha20Poly1305ProtoSerialization.a(((ChaCha20Poly1305Parameters) parameters).getVariant())).build());
        }
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 1:
                ParametersSerializer parametersSerializer = AesGcmSivProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.AES_GCM_SIV_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesGcmSivProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesGcmSivKey from = com.google.crypto.tink.proto.AesGcmSivKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return AesGcmSivKey.builder().setParameters(AesGcmSivParameters.builder().setKeySizeBytes(from.getKeyValue().size()).setVariant(AesGcmSivProtoSerialization.b(protoKeySerialization.getOutputPrefixType())).build()).setKeyBytes(SecretBytes.copyFrom(from.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException unused) {
                    j("Parsing AesGcmSivKey failed");
                    return null;
                }
            case 8:
                ParametersSerializer parametersSerializer2 = AesSivProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(DeterministicAeadConfig.AES_SIV_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to AesSivParameters.parseParameters");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.AesSivKey from2 = com.google.crypto.tink.proto.AesSivKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return AesSivKey.builder().setParameters(AesSivParameters.builder().setKeySizeBytes(from2.getKeyValue().size()).setVariant(AesSivProtoSerialization.b(protoKeySerialization.getOutputPrefixType())).build()).setKeyBytes(SecretBytes.copyFrom(from2.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException unused2) {
                    j("Parsing AesSivKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer3 = ChaCha20Poly1305ProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(AeadConfig.CHACHA20_POLY1305_TYPE_URL)) {
                    jj1.h("Wrong type URL in call to ChaCha20Poly1305ProtoSerialization.parseKey");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.ChaCha20Poly1305Key from3 = com.google.crypto.tink.proto.ChaCha20Poly1305Key.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from3.getVersion() == 0) {
                        return ChaCha20Poly1305Key.create(ChaCha20Poly1305ProtoSerialization.b(protoKeySerialization.getOutputPrefixType()), SecretBytes.copyFrom(from3.getKeyValue().toByteArray(), SecretKeyAccess.requireAccess(secretKeyAccess)), protoKeySerialization.getIdRequirementOrNull());
                    }
                    throw new GeneralSecurityException("Only version 0 keys are accepted");
                } catch (InvalidProtocolBufferException unused3) {
                    j("Parsing ChaCha20Poly1305Key failed");
                    return null;
                }
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 3:
                PrimitiveConstructor primitiveConstructor = AesSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesSivParameters.builder().setKeySizeBytes(64).setVariant(AesSivParameters.Variant.NO_PREFIX).build());
            case 4:
                PrimitiveConstructor primitiveConstructor2 = AesSivKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(AesSivParameters.builder().setKeySizeBytes(64).setVariant(AesSivParameters.Variant.TINK).build());
            case 18:
                PrimitiveConstructor primitiveConstructor3 = ChaCha20Poly1305KeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.NO_PREFIX));
            default:
                PrimitiveConstructor primitiveConstructor4 = ChaCha20Poly1305KeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(ChaCha20Poly1305Parameters.create(ChaCha20Poly1305Parameters.Variant.TINK));
        }
    }
}
