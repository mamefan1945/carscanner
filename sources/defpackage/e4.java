package defpackage;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.Key;
import com.google.crypto.tink.KeyManager;
import com.google.crypto.tink.Parameters;
import com.google.crypto.tink.PrivateKeyManager;
import com.google.crypto.tink.aead.AesCtrHmacAeadKey;
import com.google.crypto.tink.aead.AesCtrHmacAeadKeyManager;
import com.google.crypto.tink.aead.AesCtrHmacAeadParameters;
import com.google.crypto.tink.aead.AesEaxKey;
import com.google.crypto.tink.aead.AesEaxKeyManager;
import com.google.crypto.tink.aead.AesEaxParameters;
import com.google.crypto.tink.aead.AesGcmKey;
import com.google.crypto.tink.aead.AesGcmKeyManager;
import com.google.crypto.tink.aead.AesGcmParameters;
import com.google.crypto.tink.aead.AesGcmSivKey;
import com.google.crypto.tink.aead.AesGcmSivKeyManager;
import com.google.crypto.tink.aead.AesGcmSivParameters;
import com.google.crypto.tink.aead.ChaCha20Poly1305Key;
import com.google.crypto.tink.aead.ChaCha20Poly1305KeyManager;
import com.google.crypto.tink.aead.ChaCha20Poly1305Parameters;
import com.google.crypto.tink.aead.KmsAeadKeyManager;
import com.google.crypto.tink.aead.KmsEnvelopeAeadKeyManager;
import com.google.crypto.tink.aead.LegacyKmsAeadKey;
import com.google.crypto.tink.aead.LegacyKmsAeadParameters;
import com.google.crypto.tink.aead.LegacyKmsEnvelopeAeadKey;
import com.google.crypto.tink.aead.LegacyKmsEnvelopeAeadParameters;
import com.google.crypto.tink.aead.XAesGcmKey;
import com.google.crypto.tink.aead.XAesGcmKeyManager;
import com.google.crypto.tink.aead.XAesGcmParameters;
import com.google.crypto.tink.aead.XChaCha20Poly1305Key;
import com.google.crypto.tink.aead.XChaCha20Poly1305KeyManager;
import com.google.crypto.tink.aead.XChaCha20Poly1305Parameters;
import com.google.crypto.tink.daead.AesSivKey;
import com.google.crypto.tink.daead.AesSivKeyManager;
import com.google.crypto.tink.daead.AesSivParameters;
import com.google.crypto.tink.hybrid.EciesAeadHkdfPrivateKeyManager;
import com.google.crypto.tink.hybrid.EciesParameters;
import com.google.crypto.tink.hybrid.EciesPrivateKey;
import com.google.crypto.tink.hybrid.EciesPublicKey;
import com.google.crypto.tink.hybrid.HpkeParameters;
import com.google.crypto.tink.hybrid.HpkePrivateKey;
import com.google.crypto.tink.hybrid.HpkePublicKey;
import com.google.crypto.tink.hybrid.internal.HpkePrivateKeyManager;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import com.google.crypto.tink.internal.BigIntegerEncoding;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.KeyManagerRegistry;
import com.google.crypto.tink.internal.LegacyProtoKey;
import com.google.crypto.tink.internal.LegacyProtoParameters;
import com.google.crypto.tink.internal.MutableKeyCreationRegistry;
import com.google.crypto.tink.internal.PrimitiveConstructor;
import com.google.crypto.tink.internal.ProtoKeySerialization;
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
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationKey;
import com.google.crypto.tink.keyderivation.PrfBasedKeyDerivationParameters;
import com.google.crypto.tink.keyderivation.internal.PrfBasedDeriverKeyManager;
import com.google.crypto.tink.mac.AesCmacKey;
import com.google.crypto.tink.mac.AesCmacKeyManager;
import com.google.crypto.tink.mac.AesCmacParameters;
import com.google.crypto.tink.mac.HmacKey;
import com.google.crypto.tink.mac.HmacKeyManager;
import com.google.crypto.tink.mac.HmacParameters;
import com.google.crypto.tink.prf.AesCmacPrfKey;
import com.google.crypto.tink.prf.AesCmacPrfKeyManager;
import com.google.crypto.tink.prf.AesCmacPrfParameters;
import com.google.crypto.tink.prf.HkdfPrfKey;
import com.google.crypto.tink.prf.HkdfPrfKeyManager;
import com.google.crypto.tink.prf.HkdfPrfParameters;
import com.google.crypto.tink.prf.HmacPrfKey;
import com.google.crypto.tink.prf.HmacPrfKeyManager;
import com.google.crypto.tink.prf.HmacPrfParameters;
import com.google.crypto.tink.prf.PrfKey;
import com.google.crypto.tink.proto.KeyData;
import com.google.crypto.tink.proto.KeyTemplate;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.crypto.tink.signature.EcdsaSignKeyManager;
import com.google.crypto.tink.signature.Ed25519Parameters;
import com.google.crypto.tink.signature.Ed25519PrivateKey;
import com.google.crypto.tink.signature.Ed25519PrivateKeyManager;
import com.google.crypto.tink.signature.Ed25519PublicKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1Parameters;
import com.google.crypto.tink.signature.RsaSsaPkcs1PrivateKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1PublicKey;
import com.google.crypto.tink.signature.RsaSsaPkcs1SignKeyManager;
import com.google.crypto.tink.signature.RsaSsaPssParameters;
import com.google.crypto.tink.signature.RsaSsaPssPrivateKey;
import com.google.crypto.tink.signature.RsaSsaPssPublicKey;
import com.google.crypto.tink.signature.RsaSsaPssSignKeyManager;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKey;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingKeyManager;
import com.google.crypto.tink.streamingaead.AesCtrHmacStreamingParameters;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKey;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingKeyManager;
import com.google.crypto.tink.streamingaead.AesGcmHkdfStreamingParameters;
import com.google.crypto.tink.subtle.Ed25519Sign;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.X25519;
import com.google.crypto.tink.util.Bytes;
import com.google.crypto.tink.util.SecretBigInteger;
import com.google.crypto.tink.util.SecretBytes;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.interfaces.ECPrivateKey;
import java.security.interfaces.ECPublicKey;
import java.security.interfaces.RSAPrivateCrtKey;
import java.security.interfaces.RSAPublicKey;
import java.security.spec.ECParameterSpec;
import java.security.spec.RSAKeyGenParameterSpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class e4 implements MutableKeyCreationRegistry.KeyCreator {
    public final /* synthetic */ byte a;

    public /* synthetic */ e4(byte b) {
        this.a = b;
    }

    @Override // com.google.crypto.tink.internal.MutableKeyCreationRegistry.KeyCreator
    public final Key a(Parameters parameters, Integer num) throws GeneralSecurityException {
        ECParameterSpec eCParameterSpec;
        EllipticCurves.CurveType curveType;
        SecretBytes secretBytesCopyFrom;
        Bytes bytesCopyFrom;
        switch (this.a) {
            case 0:
                AesCmacParameters aesCmacParameters = (AesCmacParameters) parameters;
                e4 e4Var = AesCmacKeyManager.a;
                if (aesCmacParameters.getKeySizeBytes() == 32) {
                    return AesCmacKey.builder().setParameters(aesCmacParameters).setAesKeyBytes(SecretBytes.randomBytes(aesCmacParameters.getKeySizeBytes())).setIdRequirement(num).build();
                }
                p5.j("AesCmacKey size wrong, must be 32 bytes");
                return null;
            case 1:
                AesCmacPrfParameters aesCmacPrfParameters = (AesCmacPrfParameters) parameters;
                if (num != null) {
                    PrimitiveConstructor primitiveConstructor = AesCmacPrfKeyManager.a;
                    p5.j("Id Requirement is not supported for AES CMAC PRF keys");
                    return null;
                }
                PrimitiveConstructor primitiveConstructor2 = AesCmacPrfKeyManager.a;
                if (aesCmacPrfParameters.getKeySizeBytes() == 32) {
                    return AesCmacPrfKey.create(aesCmacPrfParameters, SecretBytes.randomBytes(aesCmacPrfParameters.getKeySizeBytes()));
                }
                p5.j("Key size must be 32 bytes");
                return null;
            case 2:
                AesCtrHmacAeadParameters aesCtrHmacAeadParameters = (AesCtrHmacAeadParameters) parameters;
                PrimitiveConstructor primitiveConstructor3 = AesCtrHmacAeadKeyManager.a;
                if (aesCtrHmacAeadParameters.getAesKeySizeBytes() == 16 || aesCtrHmacAeadParameters.getAesKeySizeBytes() == 32) {
                    return AesCtrHmacAeadKey.builder().setParameters(aesCtrHmacAeadParameters).setIdRequirement(num).setAesKeyBytes(SecretBytes.randomBytes(aesCtrHmacAeadParameters.getAesKeySizeBytes())).setHmacKeyBytes(SecretBytes.randomBytes(aesCtrHmacAeadParameters.getHmacKeySizeBytes())).build();
                }
                p5.j("AES key size must be 16 or 32 bytes");
                return null;
            case 3:
                AesCtrHmacStreamingParameters aesCtrHmacStreamingParameters = (AesCtrHmacStreamingParameters) parameters;
                PrimitiveConstructor primitiveConstructor4 = AesCtrHmacStreamingKeyManager.a;
                return AesCtrHmacStreamingKey.create(aesCtrHmacStreamingParameters, SecretBytes.randomBytes(aesCtrHmacStreamingParameters.getKeySizeBytes()));
            case 4:
                AesEaxParameters aesEaxParameters = (AesEaxParameters) parameters;
                PrimitiveConstructor primitiveConstructor5 = AesEaxKeyManager.a;
                if (aesEaxParameters.getKeySizeBytes() != 24) {
                    return AesEaxKey.builder().setParameters(aesEaxParameters).setIdRequirement(num).setKeyBytes(SecretBytes.randomBytes(aesEaxParameters.getKeySizeBytes())).build();
                }
                p5.j("192 bit AES GCM Parameters are not valid");
                return null;
            case 5:
                AesGcmHkdfStreamingParameters aesGcmHkdfStreamingParameters = (AesGcmHkdfStreamingParameters) parameters;
                PrimitiveConstructor primitiveConstructor6 = AesGcmHkdfStreamingKeyManager.a;
                return AesGcmHkdfStreamingKey.create(aesGcmHkdfStreamingParameters, SecretBytes.randomBytes(aesGcmHkdfStreamingParameters.getKeySizeBytes()));
            case 6:
                AesGcmParameters aesGcmParameters = (AesGcmParameters) parameters;
                PrimitiveConstructor primitiveConstructor7 = AesGcmKeyManager.a;
                if (aesGcmParameters.getKeySizeBytes() != 24) {
                    return AesGcmKey.builder().setParameters(aesGcmParameters).setIdRequirement(num).setKeyBytes(SecretBytes.randomBytes(aesGcmParameters.getKeySizeBytes())).build();
                }
                p5.j("192 bit AES GCM Parameters are not valid");
                return null;
            case 7:
                AesGcmSivParameters aesGcmSivParameters = (AesGcmSivParameters) parameters;
                PrimitiveConstructor primitiveConstructor8 = AesGcmSivKeyManager.a;
                return AesGcmSivKey.builder().setParameters(aesGcmSivParameters).setIdRequirement(num).setKeyBytes(SecretBytes.randomBytes(aesGcmSivParameters.getKeySizeBytes())).build();
            case 8:
                AesSivParameters aesSivParameters = (AesSivParameters) parameters;
                AesSivKeyManager.a(aesSivParameters);
                return AesSivKey.builder().setParameters(aesSivParameters).setIdRequirement(num).setKeyBytes(SecretBytes.randomBytes(aesSivParameters.getKeySizeBytes())).build();
            case 9:
                PrimitiveConstructor primitiveConstructor9 = ChaCha20Poly1305KeyManager.a;
                return ChaCha20Poly1305Key.create(((ChaCha20Poly1305Parameters) parameters).getVariant(), SecretBytes.randomBytes(32), num);
            case 10:
                EcdsaParameters ecdsaParameters = (EcdsaParameters) parameters;
                PrimitiveConstructor primitiveConstructor10 = EcdsaSignKeyManager.a;
                KeyPair keyPairGenerateKeyPair = EllipticCurves.generateKeyPair(ecdsaParameters.getCurveType().toParameterSpec());
                ECPublicKey eCPublicKey = (ECPublicKey) keyPairGenerateKeyPair.getPublic();
                ECPrivateKey eCPrivateKey = (ECPrivateKey) keyPairGenerateKeyPair.getPrivate();
                return EcdsaPrivateKey.builder().setPublicKey(EcdsaPublicKey.builder().setParameters(ecdsaParameters).setIdRequirement(num).setPublicPoint(eCPublicKey.getW()).build()).setPrivateValue(SecretBigInteger.fromBigInteger(eCPrivateKey.getS(), InsecureSecretKeyAccess.get())).build();
            case 11:
                EciesParameters eciesParameters = (EciesParameters) parameters;
                PrimitiveConstructor primitiveConstructor11 = EciesAeadHkdfPrivateKeyManager.a;
                EciesParameters.CurveType curveType2 = eciesParameters.getCurveType();
                if (curveType2 == EciesParameters.CurveType.NIST_P256) {
                    eCParameterSpec = EllipticCurvesUtil.NIST_P256_PARAMS;
                } else if (curveType2 == EciesParameters.CurveType.NIST_P384) {
                    eCParameterSpec = EllipticCurvesUtil.NIST_P384_PARAMS;
                } else {
                    if (curveType2 != EciesParameters.CurveType.NIST_P521) {
                        my1.i(curveType2, "Unsupported curve type: ");
                        return null;
                    }
                    eCParameterSpec = EllipticCurvesUtil.NIST_P521_PARAMS;
                }
                KeyPair keyPairGenerateKeyPair2 = EllipticCurves.generateKeyPair(eCParameterSpec);
                return EciesPrivateKey.createForNistCurve(EciesPublicKey.createForNistCurve(eciesParameters, ((ECPublicKey) keyPairGenerateKeyPair2.getPublic()).getW(), num), SecretBigInteger.fromBigInteger(((ECPrivateKey) keyPairGenerateKeyPair2.getPrivate()).getS(), InsecureSecretKeyAccess.get()));
            case 12:
                PrimitiveConstructor primitiveConstructor12 = Ed25519PrivateKeyManager.a;
                Ed25519Sign.KeyPair keyPairNewKeyPair = Ed25519Sign.KeyPair.newKeyPair();
                return Ed25519PrivateKey.create(Ed25519PublicKey.create(((Ed25519Parameters) parameters).getVariant(), Bytes.copyFrom(keyPairNewKeyPair.getPublicKey()), num), SecretBytes.copyFrom(keyPairNewKeyPair.getPrivateKey(), InsecureSecretKeyAccess.get()));
            case 13:
                HkdfPrfParameters hkdfPrfParameters = (HkdfPrfParameters) parameters;
                if (num == null) {
                    HkdfPrfKeyManager.a(hkdfPrfParameters);
                    return HkdfPrfKey.builder().setParameters(hkdfPrfParameters).setKeyBytes(SecretBytes.randomBytes(hkdfPrfParameters.getKeySizeBytes())).build();
                }
                PrimitiveConstructor primitiveConstructor13 = HkdfPrfKeyManager.a;
                p5.j("Id Requirement is not supported for HKDF PRF keys");
                return null;
            case 14:
                HmacParameters hmacParameters = (HmacParameters) parameters;
                PrimitiveConstructor primitiveConstructor14 = HmacKeyManager.a;
                return HmacKey.builder().setParameters(hmacParameters).setKeyBytes(SecretBytes.randomBytes(hmacParameters.getKeySizeBytes())).setIdRequirement(num).build();
            case 15:
                HmacPrfParameters hmacPrfParameters = (HmacPrfParameters) parameters;
                PrimitiveConstructor primitiveConstructor15 = HmacPrfKeyManager.a;
                if (num == null) {
                    return HmacPrfKey.builder().setParameters(hmacPrfParameters).setKeyBytes(SecretBytes.randomBytes(hmacPrfParameters.getKeySizeBytes())).build();
                }
                p5.j("Id Requirement is not supported for HMAC PRF keys");
                return null;
            case 16:
                HpkeParameters hpkeParameters = (HpkeParameters) parameters;
                PrimitiveConstructor primitiveConstructor16 = HpkePrivateKeyManager.a;
                aj0 aj0Var = hpkeParameters.a;
                if (aj0Var.equals(aj0.DHKEM_X25519_HKDF_SHA256)) {
                    byte[] bArrGeneratePrivateKey = X25519.generatePrivateKey();
                    secretBytesCopyFrom = SecretBytes.copyFrom(bArrGeneratePrivateKey, InsecureSecretKeyAccess.get());
                    bytesCopyFrom = Bytes.copyFrom(X25519.publicFromPrivate(bArrGeneratePrivateKey));
                } else {
                    aj0 aj0Var2 = aj0.DHKEM_P256_HKDF_SHA256;
                    if (aj0Var != aj0Var2 && aj0Var != aj0.DHKEM_P384_HKDF_SHA384 && aj0Var != aj0.DHKEM_P521_HKDF_SHA512) {
                        p5.j("Unknown KEM ID");
                        return null;
                    }
                    byte[] bArr = HpkeUtil.BASE_MODE;
                    if (aj0Var == aj0Var2) {
                        curveType = EllipticCurves.CurveType.NIST_P256;
                    } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
                        curveType = EllipticCurves.CurveType.NIST_P384;
                    } else {
                        if (aj0Var != aj0.DHKEM_P521_HKDF_SHA512) {
                            p5.j("Unrecognized NIST HPKE KEM identifier");
                            return null;
                        }
                        curveType = EllipticCurves.CurveType.NIST_P521;
                    }
                    KeyPair keyPairGenerateKeyPair3 = EllipticCurves.generateKeyPair(curveType);
                    Bytes bytesCopyFrom2 = Bytes.copyFrom(EllipticCurves.pointEncode(curveType, EllipticCurves.PointFormatType.UNCOMPRESSED, ((ECPublicKey) keyPairGenerateKeyPair3.getPublic()).getW()));
                    secretBytesCopyFrom = SecretBytes.copyFrom(BigIntegerEncoding.toBigEndianBytesOfFixedLength(((ECPrivateKey) keyPairGenerateKeyPair3.getPrivate()).getS(), HpkeUtil.a(aj0Var)), InsecureSecretKeyAccess.get());
                    bytesCopyFrom = bytesCopyFrom2;
                }
                return HpkePrivateKey.create(HpkePublicKey.create(hpkeParameters, bytesCopyFrom, num), secretBytesCopyFrom);
            case 17:
                JwtEcdsaParameters jwtEcdsaParameters = (JwtEcdsaParameters) parameters;
                PrivateKeyManager privateKeyManager = JwtEcdsaSignKeyManager.a;
                KeyPair keyPairGenerateKeyPair4 = EllipticCurves.generateKeyPair(jwtEcdsaParameters.getAlgorithm().b);
                ECPublicKey eCPublicKey2 = (ECPublicKey) keyPairGenerateKeyPair4.getPublic();
                ECPrivateKey eCPrivateKey2 = (ECPrivateKey) keyPairGenerateKeyPair4.getPrivate();
                JwtEcdsaPublicKey.Builder publicPoint = JwtEcdsaPublicKey.builder().setParameters(jwtEcdsaParameters).setPublicPoint(eCPublicKey2.getW());
                if (num != null) {
                    publicPoint.setIdRequirement(num);
                }
                return JwtEcdsaPrivateKey.create(publicPoint.build(), SecretBigInteger.fromBigInteger(eCPrivateKey2.getS(), InsecureSecretKeyAccess.get()));
            case 18:
                JwtHmacParameters jwtHmacParameters = (JwtHmacParameters) parameters;
                JwtHmacKeyManager.a(jwtHmacParameters);
                JwtHmacKey.Builder keyBytes = JwtHmacKey.builder().setParameters(jwtHmacParameters).setKeyBytes(SecretBytes.randomBytes(jwtHmacParameters.getKeySizeBytes()));
                if (jwtHmacParameters.hasIdRequirement()) {
                    if (num == null) {
                        p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                        return null;
                    }
                    keyBytes.setIdRequirement(num.intValue());
                }
                return keyBytes.build();
            case 19:
                JwtRsaSsaPkcs1Parameters jwtRsaSsaPkcs1Parameters = (JwtRsaSsaPkcs1Parameters) parameters;
                PrivateKeyManager privateKeyManager2 = JwtRsaSsaPkcs1SignKeyManager.a;
                KeyPairGenerator engineFactory = EngineFactory.KEY_PAIR_GENERATOR.getInstance("RSA");
                engineFactory.initialize(new RSAKeyGenParameterSpec(jwtRsaSsaPkcs1Parameters.getModulusSizeBits(), new BigInteger(1, jwtRsaSsaPkcs1Parameters.getPublicExponent().toByteArray())));
                KeyPair keyPairGenerateKeyPair5 = engineFactory.generateKeyPair();
                RSAPublicKey rSAPublicKey = (RSAPublicKey) keyPairGenerateKeyPair5.getPublic();
                RSAPrivateCrtKey rSAPrivateCrtKey = (RSAPrivateCrtKey) keyPairGenerateKeyPair5.getPrivate();
                JwtRsaSsaPkcs1PublicKey.Builder modulus = JwtRsaSsaPkcs1PublicKey.builder().setParameters(jwtRsaSsaPkcs1Parameters).setModulus(rSAPublicKey.getModulus());
                if (num != null) {
                    modulus.setIdRequirement(num);
                }
                return JwtRsaSsaPkcs1PrivateKey.builder().setPublicKey(modulus.build()).setPrimes(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getPrimeP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getPrimeQ(), InsecureSecretKeyAccess.get())).setPrivateExponent(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getPrivateExponent(), InsecureSecretKeyAccess.get())).setPrimeExponents(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getPrimeExponentP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getPrimeExponentQ(), InsecureSecretKeyAccess.get())).setCrtCoefficient(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey.getCrtCoefficient(), InsecureSecretKeyAccess.get())).build();
            case 20:
                JwtRsaSsaPssParameters jwtRsaSsaPssParameters = (JwtRsaSsaPssParameters) parameters;
                PrivateKeyManager privateKeyManager3 = JwtRsaSsaPssSignKeyManager.a;
                KeyPairGenerator engineFactory2 = EngineFactory.KEY_PAIR_GENERATOR.getInstance("RSA");
                engineFactory2.initialize(new RSAKeyGenParameterSpec(jwtRsaSsaPssParameters.getModulusSizeBits(), new BigInteger(1, jwtRsaSsaPssParameters.getPublicExponent().toByteArray())));
                KeyPair keyPairGenerateKeyPair6 = engineFactory2.generateKeyPair();
                RSAPublicKey rSAPublicKey2 = (RSAPublicKey) keyPairGenerateKeyPair6.getPublic();
                RSAPrivateCrtKey rSAPrivateCrtKey2 = (RSAPrivateCrtKey) keyPairGenerateKeyPair6.getPrivate();
                JwtRsaSsaPssPublicKey.Builder modulus2 = JwtRsaSsaPssPublicKey.builder().setParameters(jwtRsaSsaPssParameters).setModulus(rSAPublicKey2.getModulus());
                if (num != null) {
                    modulus2.setIdRequirement(num);
                }
                return JwtRsaSsaPssPrivateKey.builder().setPublicKey(modulus2.build()).setPrimes(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getPrimeP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getPrimeQ(), InsecureSecretKeyAccess.get())).setPrivateExponent(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getPrivateExponent(), InsecureSecretKeyAccess.get())).setPrimeExponents(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getPrimeExponentP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getPrimeExponentQ(), InsecureSecretKeyAccess.get())).setCrtCoefficient(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey2.getCrtCoefficient(), InsecureSecretKeyAccess.get())).build();
            case 21:
                PrimitiveConstructor primitiveConstructor17 = KmsAeadKeyManager.a;
                return LegacyKmsAeadKey.create((LegacyKmsAeadParameters) parameters, num);
            case 22:
                KeyManager keyManager = KmsEnvelopeAeadKeyManager.a;
                return LegacyKmsEnvelopeAeadKey.create((LegacyKmsEnvelopeAeadParameters) parameters, num);
            case 23:
                MutableKeyCreationRegistry mutableKeyCreationRegistry = MutableKeyCreationRegistry.b;
                KeyTemplate keyTemplate = ((LegacyProtoParameters) parameters).getSerialization().getKeyTemplate();
                KeyManager<?> untypedKeyManager = KeyManagerRegistry.globalInstance().getUntypedKeyManager(keyTemplate.getTypeUrl());
                if (KeyManagerRegistry.globalInstance().isNewKeyAllowed(keyTemplate.getTypeUrl())) {
                    KeyData keyDataNewKeyData = untypedKeyManager.newKeyData(keyTemplate.getValue());
                    return new LegacyProtoKey(ProtoKeySerialization.create(keyDataNewKeyData.getTypeUrl(), keyDataNewKeyData.getValue(), keyDataNewKeyData.getKeyMaterialType(), keyTemplate.getOutputPrefixType(), num), InsecureSecretKeyAccess.get());
                }
                p5.j("Creating new keys is not allowed.");
                return null;
            case 24:
                PrfBasedKeyDerivationParameters prfBasedKeyDerivationParameters = (PrfBasedKeyDerivationParameters) parameters;
                PrimitiveConstructor primitiveConstructor18 = PrfBasedDeriverKeyManager.a;
                Key keyCreateKey = MutableKeyCreationRegistry.globalInstance().createKey(prfBasedKeyDerivationParameters.getPrfParameters(), null);
                if (keyCreateKey instanceof PrfKey) {
                    return PrfBasedKeyDerivationKey.create(prfBasedKeyDerivationParameters, (PrfKey) keyCreateKey, num);
                }
                StringBuilder sb = new StringBuilder("Failed to create PrfKey from parameters");
                sb.append(prfBasedKeyDerivationParameters.getPrfParameters());
                Class<?> cls = keyCreateKey.getClass();
                sb.append(", instead got ");
                sb.append(cls);
                throw new GeneralSecurityException(sb.toString());
            case 25:
                RsaSsaPkcs1Parameters rsaSsaPkcs1Parameters = (RsaSsaPkcs1Parameters) parameters;
                PrimitiveConstructor primitiveConstructor19 = RsaSsaPkcs1SignKeyManager.a;
                KeyPairGenerator engineFactory3 = EngineFactory.KEY_PAIR_GENERATOR.getInstance("RSA");
                engineFactory3.initialize(new RSAKeyGenParameterSpec(rsaSsaPkcs1Parameters.getModulusSizeBits(), new BigInteger(1, rsaSsaPkcs1Parameters.getPublicExponent().toByteArray())));
                KeyPair keyPairGenerateKeyPair7 = engineFactory3.generateKeyPair();
                RSAPublicKey rSAPublicKey3 = (RSAPublicKey) keyPairGenerateKeyPair7.getPublic();
                RSAPrivateCrtKey rSAPrivateCrtKey3 = (RSAPrivateCrtKey) keyPairGenerateKeyPair7.getPrivate();
                return RsaSsaPkcs1PrivateKey.builder().setPublicKey(RsaSsaPkcs1PublicKey.builder().setParameters(rsaSsaPkcs1Parameters).setModulus(rSAPublicKey3.getModulus()).setIdRequirement(num).build()).setPrimes(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getPrimeP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getPrimeQ(), InsecureSecretKeyAccess.get())).setPrivateExponent(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getPrivateExponent(), InsecureSecretKeyAccess.get())).setPrimeExponents(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getPrimeExponentP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getPrimeExponentQ(), InsecureSecretKeyAccess.get())).setCrtCoefficient(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey3.getCrtCoefficient(), InsecureSecretKeyAccess.get())).build();
            case 26:
                RsaSsaPssParameters rsaSsaPssParameters = (RsaSsaPssParameters) parameters;
                PrimitiveConstructor primitiveConstructor20 = RsaSsaPssSignKeyManager.a;
                KeyPairGenerator engineFactory4 = EngineFactory.KEY_PAIR_GENERATOR.getInstance("RSA");
                engineFactory4.initialize(new RSAKeyGenParameterSpec(rsaSsaPssParameters.getModulusSizeBits(), new BigInteger(1, rsaSsaPssParameters.getPublicExponent().toByteArray())));
                KeyPair keyPairGenerateKeyPair8 = engineFactory4.generateKeyPair();
                RSAPublicKey rSAPublicKey4 = (RSAPublicKey) keyPairGenerateKeyPair8.getPublic();
                RSAPrivateCrtKey rSAPrivateCrtKey4 = (RSAPrivateCrtKey) keyPairGenerateKeyPair8.getPrivate();
                return RsaSsaPssPrivateKey.builder().setPublicKey(RsaSsaPssPublicKey.builder().setParameters(rsaSsaPssParameters).setModulus(rSAPublicKey4.getModulus()).setIdRequirement(num).build()).setPrimes(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getPrimeP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getPrimeQ(), InsecureSecretKeyAccess.get())).setPrivateExponent(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getPrivateExponent(), InsecureSecretKeyAccess.get())).setPrimeExponents(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getPrimeExponentP(), InsecureSecretKeyAccess.get()), SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getPrimeExponentQ(), InsecureSecretKeyAccess.get())).setCrtCoefficient(SecretBigInteger.fromBigInteger(rSAPrivateCrtKey4.getCrtCoefficient(), InsecureSecretKeyAccess.get())).build();
            case 27:
                e4 e4Var2 = XAesGcmKeyManager.a;
                return XAesGcmKey.create((XAesGcmParameters) parameters, SecretBytes.randomBytes(32), num);
            default:
                PrimitiveConstructor primitiveConstructor21 = XChaCha20Poly1305KeyManager.a;
                return XChaCha20Poly1305Key.create(((XChaCha20Poly1305Parameters) parameters).getVariant(), SecretBytes.randomBytes(32), num);
        }
    }
}
