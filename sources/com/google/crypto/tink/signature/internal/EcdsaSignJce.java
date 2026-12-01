package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.InsecureSecretKeyAccess;
import com.google.crypto.tink.PublicKeySign;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPrivateKey;
import com.google.crypto.tink.signature.EcdsaPublicKey;
import com.google.crypto.tink.subtle.Bytes;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.subtle.EngineFactory;
import com.google.crypto.tink.subtle.Enums;
import com.google.crypto.tink.subtle.SubtleUtil;
import com.google.errorprone.annotations.Immutable;
import defpackage.cs;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.KeyFactory;
import java.security.Provider;
import java.security.Signature;
import java.security.interfaces.ECPrivateKey;
import java.security.spec.ECPrivateKeySpec;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EcdsaSignJce implements PublicKeySign {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final byte[] g = new byte[0];
    public static final byte[] h = {0};
    public final ECPrivateKey a;
    public final String b;
    public final EllipticCurves.EcdsaEncoding c;
    public final byte[] d;
    public final byte[] e;
    public final Provider f;

    private EcdsaSignJce(ECPrivateKey eCPrivateKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding, byte[] bArr, byte[] bArr2, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use ECDSA in FIPS-mode, as BoringCrypto is not available.");
            throw null;
        }
        this.a = eCPrivateKey;
        this.b = SubtleUtil.toEcdsaAlgo(hashType);
        this.c = ecdsaEncoding;
        this.d = bArr;
        this.e = bArr2;
        this.f = provider;
    }

    public static EcdsaSignJce a(EcdsaPrivateKey ecdsaPrivateKey, Provider provider) {
        Enums.HashType hashType = (Enums.HashType) EcdsaVerifyJce.i.toProtoEnum(ecdsaPrivateKey.a.getParameters().getHashType());
        EnumTypeProtoConverter enumTypeProtoConverter = EcdsaVerifyJce.j;
        EcdsaPublicKey ecdsaPublicKey = ecdsaPrivateKey.a;
        return new EcdsaSignJce((ECPrivateKey) (provider != null ? KeyFactory.getInstance("EC", provider) : EngineFactory.KEY_FACTORY.getInstance("EC")).generatePrivate(new ECPrivateKeySpec(ecdsaPrivateKey.getPrivateValue().getBigInteger(InsecureSecretKeyAccess.get()), EllipticCurves.getCurveSpec((EllipticCurves.CurveType) EcdsaVerifyJce.k.toProtoEnum(ecdsaPublicKey.getParameters().getCurveType())))), hashType, (EllipticCurves.EcdsaEncoding) enumTypeProtoConverter.toProtoEnum(ecdsaPublicKey.getParameters().getSignatureEncoding()), ecdsaPrivateKey.getOutputPrefix().toByteArray(), ecdsaPublicKey.getParameters().getVariant().equals(EcdsaParameters.Variant.LEGACY) ? h : g, provider);
    }

    public static PublicKeySign create(EcdsaPrivateKey ecdsaPrivateKey) {
        return a(ecdsaPrivateKey, ConscryptUtil.providerOrNull());
    }

    public static PublicKeySign createWithProvider(EcdsaPrivateKey ecdsaPrivateKey, Provider provider) {
        if (provider != null) {
            return a(ecdsaPrivateKey, provider);
        }
        cs.h("provider must not be null");
        return null;
    }

    @Override // com.google.crypto.tink.PublicKeySign
    public byte[] sign(byte[] bArr) throws GeneralSecurityException {
        String str = this.b;
        Provider provider = this.f;
        Signature signature = provider != null ? Signature.getInstance(str, provider) : EngineFactory.SIGNATURE.getInstance(str);
        ECPrivateKey eCPrivateKey = this.a;
        signature.initSign(eCPrivateKey);
        signature.update(bArr);
        byte[] bArr2 = this.e;
        if (bArr2.length > 0) {
            signature.update(bArr2);
        }
        byte[] bArrSign = signature.sign();
        if (this.c == EllipticCurves.EcdsaEncoding.IEEE_P1363) {
            bArrSign = EllipticCurves.ecdsaDer2Ieee(bArrSign, EllipticCurves.fieldSizeInBytes(eCPrivateKey.getParams().getCurve()) * 2);
        }
        byte[] bArr3 = this.d;
        return bArr3.length == 0 ? bArrSign : Bytes.concat(bArr3, bArrSign);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public EcdsaSignJce(ECPrivateKey eCPrivateKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding) {
        byte[] bArr = g;
        this(eCPrivateKey, hashType, ecdsaEncoding, bArr, bArr, ConscryptUtil.providerOrNull());
    }
}
