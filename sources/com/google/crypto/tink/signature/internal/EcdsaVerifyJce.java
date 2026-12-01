package com.google.crypto.tink.signature.internal;

import com.google.crypto.tink.PublicKeyVerify;
import com.google.crypto.tink.config.internal.TinkFipsUtil;
import com.google.crypto.tink.internal.ConscryptUtil;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.EnumTypeProtoConverter;
import com.google.crypto.tink.internal.Util;
import com.google.crypto.tink.signature.EcdsaParameters;
import com.google.crypto.tink.signature.EcdsaPublicKey;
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
import java.security.interfaces.ECPublicKey;
import java.security.spec.ECPublicKeySpec;
import java.util.Arrays;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EcdsaVerifyJce implements PublicKeyVerify {
    public static final TinkFipsUtil.AlgorithmFipsCompatibility FIPS = TinkFipsUtil.AlgorithmFipsCompatibility.ALGORITHM_REQUIRES_BORINGCRYPTO;
    public static final byte[] g = new byte[0];
    public static final byte[] h = {0};
    public static final EnumTypeProtoConverter i = EnumTypeProtoConverter.builder().add(Enums.HashType.SHA256, EcdsaParameters.HashType.SHA256).add(Enums.HashType.SHA384, EcdsaParameters.HashType.SHA384).add(Enums.HashType.SHA512, EcdsaParameters.HashType.SHA512).build();
    public static final EnumTypeProtoConverter j = EnumTypeProtoConverter.builder().add(EllipticCurves.EcdsaEncoding.IEEE_P1363, EcdsaParameters.SignatureEncoding.IEEE_P1363).add(EllipticCurves.EcdsaEncoding.DER, EcdsaParameters.SignatureEncoding.DER).build();
    public static final EnumTypeProtoConverter k = EnumTypeProtoConverter.builder().add(EllipticCurves.CurveType.NIST_P256, EcdsaParameters.CurveType.NIST_P256).add(EllipticCurves.CurveType.NIST_P384, EcdsaParameters.CurveType.NIST_P384).add(EllipticCurves.CurveType.NIST_P521, EcdsaParameters.CurveType.NIST_P521).build();
    public final ECPublicKey a;
    public final String b;
    public final EllipticCurves.EcdsaEncoding c;
    public final byte[] d;
    public final byte[] e;
    public final Provider f;

    private EcdsaVerifyJce(ECPublicKey eCPublicKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding, byte[] bArr, byte[] bArr2, Provider provider) throws GeneralSecurityException {
        if (!FIPS.isCompatible()) {
            p5.j("Can not use ECDSA in FIPS-mode, as BoringCrypto is not available.");
            throw null;
        }
        this.b = SubtleUtil.toEcdsaAlgo(hashType);
        this.a = eCPublicKey;
        this.c = ecdsaEncoding;
        this.d = bArr;
        this.e = bArr2;
        this.f = provider;
    }

    public static PublicKeyVerify create(EcdsaPublicKey ecdsaPublicKey) {
        return createWithProviderOrNull(ecdsaPublicKey, ConscryptUtil.providerOrNull());
    }

    public static PublicKeyVerify createWithProvider(EcdsaPublicKey ecdsaPublicKey, Provider provider) {
        if (provider != null) {
            return createWithProviderOrNull(ecdsaPublicKey, provider);
        }
        cs.h("provider must not be null");
        return null;
    }

    public static PublicKeyVerify createWithProviderOrNull(EcdsaPublicKey ecdsaPublicKey, @Nullable Provider provider) {
        return new EcdsaVerifyJce((ECPublicKey) (provider != null ? KeyFactory.getInstance("EC", provider) : EngineFactory.KEY_FACTORY.getInstance("EC")).generatePublic(new ECPublicKeySpec(ecdsaPublicKey.getPublicPoint(), EllipticCurves.getCurveSpec((EllipticCurves.CurveType) k.toProtoEnum(ecdsaPublicKey.getParameters().getCurveType())))), (Enums.HashType) i.toProtoEnum(ecdsaPublicKey.getParameters().getHashType()), (EllipticCurves.EcdsaEncoding) j.toProtoEnum(ecdsaPublicKey.getParameters().getSignatureEncoding()), ecdsaPublicKey.getOutputPrefix().toByteArray(), ecdsaPublicKey.getParameters().getVariant().equals(EcdsaParameters.Variant.LEGACY) ? h : g, provider);
    }

    public final void a(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        boolean zVerify;
        EllipticCurves.EcdsaEncoding ecdsaEncoding = this.c;
        EllipticCurves.EcdsaEncoding ecdsaEncoding2 = EllipticCurves.EcdsaEncoding.IEEE_P1363;
        ECPublicKey eCPublicKey = this.a;
        if (ecdsaEncoding == ecdsaEncoding2) {
            if (bArr.length != EllipticCurves.fieldSizeInBytes(eCPublicKey.getParams().getCurve()) * 2) {
                p5.j("Invalid signature");
                return;
            }
            bArr = EllipticCurves.ecdsaIeee2Der(bArr);
        }
        if (!EllipticCurves.isValidDerEncoding(bArr)) {
            p5.j("Invalid signature");
            return;
        }
        String str = this.b;
        Provider provider = this.f;
        Signature signature = provider != null ? Signature.getInstance(str, provider) : EngineFactory.SIGNATURE.getInstance(str);
        signature.initVerify(eCPublicKey);
        signature.update(bArr2);
        byte[] bArr3 = this.e;
        if (bArr3.length > 0) {
            signature.update(bArr3);
        }
        try {
            zVerify = signature.verify(bArr);
        } catch (RuntimeException unused) {
            zVerify = false;
        }
        if (zVerify) {
            return;
        }
        p5.j("Invalid signature");
    }

    @Override // com.google.crypto.tink.PublicKeyVerify
    public void verify(byte[] bArr, byte[] bArr2) throws GeneralSecurityException {
        byte[] bArr3 = this.d;
        if (bArr3.length == 0) {
            a(bArr, bArr2);
        } else if (Util.isPrefix(bArr3, bArr)) {
            a(Arrays.copyOfRange(bArr, bArr3.length, bArr.length), bArr2);
        } else {
            p5.j("Invalid signature (output prefix mismatch)");
        }
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public EcdsaVerifyJce(ECPublicKey eCPublicKey, Enums.HashType hashType, EllipticCurves.EcdsaEncoding ecdsaEncoding) {
        byte[] bArr = g;
        this(eCPublicKey, hashType, ecdsaEncoding, bArr, bArr, ConscryptUtil.providerOrNull());
        EllipticCurvesUtil.checkPointOnCurve(eCPublicKey.getW(), eCPublicKey.getParams().getCurve());
    }
}
