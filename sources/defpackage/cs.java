package defpackage;

import android.view.View;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.WindowInsetsCompat;
import androidx.drawerlayout.widget.DrawerLayout;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.SecretKeyAccess;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.XChaCha20Poly1305Parameters;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.daead.internal.LegacyFullDeterministicAead;
import com.google.crypto.tink.hybrid.EciesAeadHkdfPrivateKeyManager;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.internal.BigIntegerEncoding;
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
import com.google.crypto.tink.proto.EcdsaKeyFormat;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.shaded.protobuf.ByteString;
import com.google.crypto.tink.shaded.protobuf.ExtensionRegistryLite;
import com.google.crypto.tink.shaded.protobuf.InvalidProtocolBufferException;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.crypto.tink.signature.EcdsaSignKeyManager;
import com.google.crypto.tink.signature.SignatureConfig;
import com.google.crypto.tink.signature.internal.EcdsaProtoSerialization;
import com.google.crypto.tink.util.SecretBigInteger;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.Set;
import java.util.TreeMap;
import java.util.TreeSet;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.ConcurrentSkipListMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class cs implements i81, PrimitiveConstructor.PrimitiveConstructionFunction, OnApplyWindowInsetsListener, ParametersSerializer.ParametersSerializationFunction, ParametersParser.ParametersParsingFunction, KeySerializer.KeySerializationFunction, KeyParser.KeyParsingFunction, TinkBugException.ThrowingSupplier {
    public final /* synthetic */ byte a;

    public /* synthetic */ cs(byte b) {
        this.a = b;
    }

    public static /* synthetic */ void a(Object obj, String str) {
        throw new IllegalArgumentException(str + obj);
    }

    public static /* synthetic */ void h(String str) {
        throw new NullPointerException(str);
    }

    public static /* synthetic */ void i(String str, Object obj, Object obj2, Object obj3) {
        throw new IllegalArgumentException(str + obj + obj2 + obj3);
    }

    public static /* synthetic */ void j(Object obj, String str) {
        throw new IllegalStateException((str + obj).toString());
    }

    @Override // com.google.crypto.tink.internal.KeySerializer.KeySerializationFunction
    public ProtoKeySerialization b(Key key, SecretKeyAccess secretKeyAccess) {
        switch (this.a) {
            case 19:
                EcdsaPublicKey ecdsaPublicKey = (EcdsaPublicKey) key;
                return ProtoKeySerialization.create(SignatureConfig.ECDSA_PUBLIC_KEY_TYPE_URL, EcdsaProtoSerialization.c(ecdsaPublicKey).toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PUBLIC, EcdsaProtoSerialization.f(ecdsaPublicKey.getParameters().getVariant()), ecdsaPublicKey.getIdRequirementOrNull());
            default:
                EcdsaPrivateKey ecdsaPrivateKey = (EcdsaPrivateKey) key;
                ParametersSerializer parametersSerializer = EcdsaProtoSerialization.a;
                return ProtoKeySerialization.create(SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL, com.google.crypto.tink.proto.EcdsaPrivateKey.newBuilder().setPublicKey(EcdsaProtoSerialization.c(ecdsaPrivateKey.getPublicKey())).setKeyValue(ByteString.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(ecdsaPrivateKey.getPrivateValue().getBigInteger(SecretKeyAccess.requireAccess(secretKeyAccess)), EcdsaProtoSerialization.a(ecdsaPrivateKey.a.getParameters().getCurveType())))).build().toByteString(), KeyData.KeyMaterialType.ASYMMETRIC_PRIVATE, EcdsaProtoSerialization.f(ecdsaPrivateKey.a.getParameters().getVariant()), ecdsaPrivateKey.getIdRequirementOrNull());
        }
    }

    @Override // com.google.crypto.tink.internal.PrimitiveConstructor.PrimitiveConstructionFunction
    public Object c(Key key) {
        return LegacyFullDeterministicAead.create((LegacyProtoKey) key);
    }

    @Override // com.google.crypto.tink.internal.ParametersParser.ParametersParsingFunction
    public Parameters d(Serialization serialization) throws GeneralSecurityException {
        ProtoParametersSerialization protoParametersSerialization = (ProtoParametersSerialization) serialization;
        ParametersSerializer parametersSerializer = EcdsaProtoSerialization.a;
        if (!b2.y(protoParametersSerialization, SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL)) {
            jj1.h(b2.n(protoParametersSerialization, new StringBuilder("Wrong type URL in call to EcdsaProtoSerialization.parseParameters: ")));
            return null;
        }
        try {
            EcdsaKeyFormat from = EcdsaKeyFormat.parseFrom(protoParametersSerialization.getKeyTemplate().getValue(), ExtensionRegistryLite.getEmptyRegistry());
            return EcdsaParameters.builder().setHashType(EcdsaProtoSerialization.e(from.getParams().getHashType())).setSignatureEncoding(EcdsaProtoSerialization.g(from.getParams().getEncoding())).setCurveType(EcdsaProtoSerialization.d(from.getParams().getCurve())).setVariant(EcdsaProtoSerialization.h(protoParametersSerialization.getKeyTemplate().getOutputPrefixType())).build();
        } catch (InvalidProtocolBufferException e) {
            kq0.m("Parsing EcdsaParameters failed: ", e);
            return null;
        }
    }

    @Override // com.google.crypto.tink.internal.ParametersSerializer.ParametersSerializationFunction
    public ProtoParametersSerialization e(Parameters parameters) {
        EcdsaParameters ecdsaParameters = (EcdsaParameters) parameters;
        ParametersSerializer parametersSerializer = EcdsaProtoSerialization.a;
        return ProtoParametersSerialization.create(KeyTemplate.newBuilder().setTypeUrl(SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL).setValue(EcdsaKeyFormat.newBuilder().setParams(EcdsaProtoSerialization.b(ecdsaParameters)).build().toByteString()).setOutputPrefixType(EcdsaProtoSerialization.f(ecdsaParameters.getVariant())).build());
    }

    @Override // com.google.crypto.tink.internal.KeyParser.KeyParsingFunction
    public Key f(Serialization serialization, SecretKeyAccess secretKeyAccess) throws GeneralSecurityException {
        ProtoKeySerialization protoKeySerialization = (ProtoKeySerialization) serialization;
        switch (this.a) {
            case 20:
                ParametersSerializer parametersSerializer = EcdsaProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.ECDSA_PUBLIC_KEY_TYPE_URL)) {
                    a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EcdsaProtoSerialization.parsePublicKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.EcdsaPublicKey from = com.google.crypto.tink.proto.EcdsaPublicKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return EcdsaPublicKey.builder().setParameters(EcdsaParameters.builder().setHashType(EcdsaProtoSerialization.e(from.getParams().getHashType())).setSignatureEncoding(EcdsaProtoSerialization.g(from.getParams().getEncoding())).setCurveType(EcdsaProtoSerialization.d(from.getParams().getCurve())).setVariant(EcdsaProtoSerialization.h(protoKeySerialization.getOutputPrefixType())).build()).setPublicPoint(new ECPoint(BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getX().toByteArray()), BigIntegerEncoding.fromUnsignedBigEndianBytes(from.getY().toByteArray()))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused) {
                    p5.j("Parsing EcdsaPublicKey failed");
                    return null;
                }
            default:
                ParametersSerializer parametersSerializer2 = EcdsaProtoSerialization.a;
                if (!protoKeySerialization.getTypeUrl().equals(SignatureConfig.ECDSA_PRIVATE_KEY_TYPE_URL)) {
                    a(protoKeySerialization.getTypeUrl(), "Wrong type URL in call to EcdsaProtoSerialization.parsePrivateKey: ");
                    return null;
                }
                try {
                    com.google.crypto.tink.proto.EcdsaPrivateKey from2 = com.google.crypto.tink.proto.EcdsaPrivateKey.parseFrom(protoKeySerialization.getValue(), ExtensionRegistryLite.getEmptyRegistry());
                    if (from2.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    com.google.crypto.tink.proto.EcdsaPublicKey publicKey = from2.getPublicKey();
                    if (publicKey.getVersion() != 0) {
                        throw new GeneralSecurityException("Only version 0 keys are accepted");
                    }
                    return EcdsaPrivateKey.builder().setPublicKey(EcdsaPublicKey.builder().setParameters(EcdsaParameters.builder().setHashType(EcdsaProtoSerialization.e(publicKey.getParams().getHashType())).setSignatureEncoding(EcdsaProtoSerialization.g(publicKey.getParams().getEncoding())).setCurveType(EcdsaProtoSerialization.d(publicKey.getParams().getCurve())).setVariant(EcdsaProtoSerialization.h(protoKeySerialization.getOutputPrefixType())).build()).setPublicPoint(new ECPoint(BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getX().toByteArray()), BigIntegerEncoding.fromUnsignedBigEndianBytes(publicKey.getY().toByteArray()))).setIdRequirement(protoKeySerialization.getIdRequirementOrNull()).build()).setPrivateValue(SecretBigInteger.fromBigInteger(BigIntegerEncoding.fromUnsignedBigEndianBytes(from2.getKeyValue().toByteArray()), SecretKeyAccess.requireAccess(secretKeyAccess))).build();
                } catch (InvalidProtocolBufferException | IllegalArgumentException unused2) {
                    p5.j("Parsing EcdsaPrivateKey failed");
                    return null;
                }
        }
    }

    @Override // defpackage.i81
    public Object g() {
        switch (this.a) {
            case 0:
                return new ms0(true);
            case 1:
                return new LinkedHashMap();
            case 2:
                return new TreeMap();
            case 3:
                return new ConcurrentHashMap();
            case 4:
                return new ConcurrentSkipListMap();
            case 5:
                return new ArrayList();
            case 6:
                return new LinkedHashSet();
            case 7:
                return new TreeSet();
            default:
                return new ArrayDeque();
        }
    }

    @Override // com.google.crypto.tink.internal.TinkBugException.ThrowingSupplier
    public Object get() {
        switch (this.a) {
            case 23:
                PrimitiveConstructor primitiveConstructor = EcdsaSignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.DER).setCurveType(EcdsaParameters.CurveType.NIST_P256).setHashType(EcdsaParameters.HashType.SHA256).setVariant(EcdsaParameters.Variant.TINK).build());
            case 24:
                PrimitiveConstructor primitiveConstructor2 = EcdsaSignKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EcdsaParameters.builder().setSignatureEncoding(EcdsaParameters.SignatureEncoding.IEEE_P1363).setCurveType(EcdsaParameters.CurveType.NIST_P256).setHashType(EcdsaParameters.HashType.SHA256).setVariant(EcdsaParameters.Variant.NO_PREFIX).build());
            case 25:
                PrimitiveConstructor primitiveConstructor3 = EciesAeadHkdfPrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.UNCOMPRESSED).setVariant(EciesParameters.Variant.TINK).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build()).build());
            case 26:
                PrimitiveConstructor primitiveConstructor4 = EciesAeadHkdfPrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.UNCOMPRESSED).setVariant(EciesParameters.Variant.TINK).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.NO_PREFIX).build()).build());
            case 27:
                PrimitiveConstructor primitiveConstructor5 = EciesAeadHkdfPrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.COMPRESSED).setVariant(EciesParameters.Variant.NO_PREFIX).setDemParameters(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16).setVariant(AesGcmParameters.Variant.NO_PREFIX).build()).build());
            case 28:
                PrimitiveConstructor primitiveConstructor6 = EciesAeadHkdfPrivateKeyManager.a;
                return com.google.crypto.tink.KeyTemplate.createFrom(EciesParameters.builder().setCurveType(EciesParameters.CurveType.NIST_P256).setHashType(EciesParameters.HashType.SHA256).setNistCurvePointFormat(EciesParameters.PointFormat.COMPRESSED).setVariant(EciesParameters.Variant.NO_PREFIX).setDemParameters(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16).setHashType(AesCtrHmacAeadParameters.HashType.SHA256).setVariant(AesCtrHmacAeadParameters.Variant.NO_PREFIX).build()).build());
            default:
                Set set = EciesParameters.g;
                HashSet hashSet = new HashSet();
                AesGcmParameters.Builder tagSizeBytes = AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(16).setTagSizeBytes(16);
                AesGcmParameters.Variant variant = AesGcmParameters.Variant.NO_PREFIX;
                hashSet.add(tagSizeBytes.setVariant(variant).build());
                hashSet.add(AesGcmParameters.builder().setIvSizeBytes(12).setKeySizeBytes(32).setTagSizeBytes(16).setVariant(variant).build());
                AesCtrHmacAeadParameters.Builder ivSizeBytes = AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(16).setHmacKeySizeBytes(32).setTagSizeBytes(16).setIvSizeBytes(16);
                AesCtrHmacAeadParameters.HashType hashType = AesCtrHmacAeadParameters.HashType.SHA256;
                AesCtrHmacAeadParameters.Builder hashType2 = ivSizeBytes.setHashType(hashType);
                AesCtrHmacAeadParameters.Variant variant2 = AesCtrHmacAeadParameters.Variant.NO_PREFIX;
                hashSet.add(hashType2.setVariant(variant2).build());
                hashSet.add(AesCtrHmacAeadParameters.builder().setAesKeySizeBytes(32).setHmacKeySizeBytes(32).setTagSizeBytes(32).setIvSizeBytes(16).setHashType(hashType).setVariant(variant2).build());
                hashSet.add(XChaCha20Poly1305Parameters.create());
                hashSet.add(AesSivParameters.builder().setKeySizeBytes(64).setVariant(AesSivParameters.Variant.NO_PREFIX).build());
                return Collections.unmodifiableSet(hashSet);
        }
    }

    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        int i = DrawerLayout.STATE_IDLE;
        ((DrawerLayout) view).setChildInsets(windowInsetsCompat, windowInsetsCompat.getSystemWindowInsets().top > 0);
        return windowInsetsCompat.consumeSystemWindowInsets();
    }
}
