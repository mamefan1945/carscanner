package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.gi0;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.security.spec.ECPoint;
import java.security.spec.EllipticCurve;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EciesPublicKey extends HybridPublicKey {
    public final EciesParameters a;
    public final ECPoint b;
    public final Bytes c;
    public final Bytes d;
    public final Integer e;

    public EciesPublicKey(EciesParameters eciesParameters, ECPoint eCPoint, Bytes bytes, Bytes bytes2, Integer num) {
        this.a = eciesParameters;
        this.b = eCPoint;
        this.c = bytes;
        this.d = bytes2;
        this.e = num;
    }

    public static Bytes a(EciesParameters.Variant variant, Integer num) {
        if (variant == EciesParameters.Variant.NO_PREFIX) {
            return OutputPrefixUtil.EMPTY_PREFIX;
        }
        if (num == null) {
            gi0.g(variant, "idRequirement must be non-null for EciesParameters.Variant: ");
            return null;
        }
        if (variant == EciesParameters.Variant.CRUNCHY) {
            return OutputPrefixUtil.getLegacyOutputPrefix(num.intValue());
        }
        if (variant == EciesParameters.Variant.TINK) {
            return OutputPrefixUtil.getTinkOutputPrefix(num.intValue());
        }
        gi0.g(variant, "Unknown EciesParameters.Variant: ");
        return null;
    }

    public static void b(EciesParameters.Variant variant, Integer num) throws GeneralSecurityException {
        EciesParameters.Variant variant2 = EciesParameters.Variant.NO_PREFIX;
        if (!variant.equals(variant2) && num == null) {
            gi0.h(variant, "'idRequirement' must be non-null for ", " variant.");
        } else if (variant == variant2 && num != null) {
            p5.j("'idRequirement' must be null for NO_PREFIX variant.");
        }
    }

    public static EciesPublicKey createForCurveX25519(EciesParameters eciesParameters, Bytes bytes, @Nullable Integer num) throws GeneralSecurityException {
        if (!eciesParameters.getCurveType().equals(EciesParameters.CurveType.X25519)) {
            p5.j("createForCurveX25519 may only be called with parameters for curve X25519");
            return null;
        }
        b(eciesParameters.getVariant(), num);
        if (bytes.size() == 32) {
            return new EciesPublicKey(eciesParameters, null, bytes, a(eciesParameters.getVariant(), num), num);
        }
        p5.j("Encoded public point byte length for X25519 curve must be 32");
        return null;
    }

    public static EciesPublicKey createForNistCurve(EciesParameters eciesParameters, ECPoint eCPoint, @Nullable Integer num) throws GeneralSecurityException {
        EllipticCurve curve;
        if (eciesParameters.getCurveType().equals(EciesParameters.CurveType.X25519)) {
            p5.j("createForNistCurve may only be called with parameters for NIST curve");
            return null;
        }
        b(eciesParameters.getVariant(), num);
        EciesParameters.CurveType curveType = eciesParameters.getCurveType();
        if (curveType == EciesParameters.CurveType.NIST_P256) {
            curve = EllipticCurves.getNistP256Params().getCurve();
        } else if (curveType == EciesParameters.CurveType.NIST_P384) {
            curve = EllipticCurves.getNistP384Params().getCurve();
        } else {
            if (curveType != EciesParameters.CurveType.NIST_P521) {
                v20.k(curveType, "Unable to determine NIST curve type for ");
                return null;
            }
            curve = EllipticCurves.getNistP521Params().getCurve();
        }
        EllipticCurvesUtil.checkPointOnCurve(eCPoint, curve);
        return new EciesPublicKey(eciesParameters, eCPoint, null, a(eciesParameters.getVariant(), num), num);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof EciesPublicKey)) {
            return false;
        }
        EciesPublicKey eciesPublicKey = (EciesPublicKey) key;
        return this.a.equals(eciesPublicKey.a) && Objects.equals(this.c, eciesPublicKey.c) && Objects.equals(this.b, eciesPublicKey.b) && Objects.equals(this.e, eciesPublicKey.e);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.e;
    }

    @Nullable
    public ECPoint getNistCurvePoint() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPublicKey
    public Bytes getOutputPrefix() {
        return this.d;
    }

    @Nullable
    public Bytes getX25519CurvePointBytes() {
        return this.c;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPublicKey, com.google.crypto.tink.Key
    public EciesParameters getParameters() {
        return this.a;
    }
}
