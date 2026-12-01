package com.google.crypto.tink.hybrid;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.subtle.EllipticCurves;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.aj0;
import defpackage.gi0;
import defpackage.my1;
import defpackage.p5;
import defpackage.v20;
import java.security.GeneralSecurityException;
import java.security.spec.EllipticCurve;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class HpkePublicKey extends HybridPublicKey {
    public final HpkeParameters a;
    public final Bytes b;
    public final Bytes c;
    public final Integer d;

    public HpkePublicKey(HpkeParameters hpkeParameters, Bytes bytes, Bytes bytes2, Integer num) {
        this.a = hpkeParameters;
        this.b = bytes;
        this.c = bytes2;
        this.d = num;
    }

    public static HpkePublicKey create(HpkeParameters hpkeParameters, Bytes bytes, @Nullable Integer num) {
        EllipticCurve curve;
        Bytes tinkOutputPrefix;
        HpkeParameters.Variant variant = hpkeParameters.getVariant();
        HpkeParameters.Variant variant2 = HpkeParameters.Variant.NO_PREFIX;
        if (!variant.equals(variant2) && num == null) {
            gi0.h(variant, "'idRequirement' must be non-null for ", " variant.");
            return null;
        }
        if (variant == variant2 && num != null) {
            p5.j("'idRequirement' must be null for NO_PREFIX variant.");
            return null;
        }
        aj0 aj0Var = hpkeParameters.a;
        int size = bytes.size();
        String str = "Encoded public key byte length for " + aj0Var + " must be %d, not " + size;
        aj0 aj0Var2 = aj0.DHKEM_P256_HKDF_SHA256;
        if (aj0Var == aj0Var2) {
            if (size != 65) {
                throw new GeneralSecurityException(String.format(str, 65));
            }
        } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
            if (size != 97) {
                throw new GeneralSecurityException(String.format(str, 97));
            }
        } else if (aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            if (size != 133) {
                throw new GeneralSecurityException(String.format(str, 133));
            }
        } else {
            if (aj0Var != aj0.DHKEM_X25519_HKDF_SHA256) {
                my1.i(aj0Var, "Unable to validate public key length for ");
                return null;
            }
            if (size != 32) {
                throw new GeneralSecurityException(String.format(str, 32));
            }
        }
        if (aj0Var == aj0Var2 || aj0Var == aj0.DHKEM_P384_HKDF_SHA384 || aj0Var == aj0.DHKEM_P521_HKDF_SHA512) {
            if (aj0Var == aj0Var2) {
                curve = EllipticCurves.getNistP256Params().getCurve();
            } else if (aj0Var == aj0.DHKEM_P384_HKDF_SHA384) {
                curve = EllipticCurves.getNistP384Params().getCurve();
            } else {
                if (aj0Var != aj0.DHKEM_P521_HKDF_SHA512) {
                    v20.k(aj0Var, "Unable to determine NIST curve type for ");
                    return null;
                }
                curve = EllipticCurves.getNistP521Params().getCurve();
            }
            EllipticCurvesUtil.checkPointOnCurve(EllipticCurves.pointDecode(curve, EllipticCurves.PointFormatType.UNCOMPRESSED, bytes.toByteArray()), curve);
        }
        HpkeParameters.Variant variant3 = hpkeParameters.getVariant();
        if (variant3 == variant2) {
            tinkOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
        } else {
            if (num == null) {
                gi0.g(variant3, "idRequirement must be non-null for HpkeParameters.Variant ");
                return null;
            }
            if (variant3 == HpkeParameters.Variant.CRUNCHY) {
                tinkOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(num.intValue());
            } else {
                if (variant3 != HpkeParameters.Variant.TINK) {
                    gi0.g(variant3, "Unknown HpkeParameters.Variant: ");
                    return null;
                }
                tinkOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(num.intValue());
            }
        }
        return new HpkePublicKey(hpkeParameters, bytes, tinkOutputPrefix, num);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof HpkePublicKey)) {
            return false;
        }
        HpkePublicKey hpkePublicKey = (HpkePublicKey) key;
        return this.a.equals(hpkePublicKey.a) && this.b.equals(hpkePublicKey.b) && Objects.equals(this.d, hpkePublicKey.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPublicKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    public Bytes getPublicKeyBytes() {
        return this.b;
    }

    @Override // com.google.crypto.tink.hybrid.HybridPublicKey, com.google.crypto.tink.Key
    public HpkeParameters getParameters() {
        return this.a;
    }
}
