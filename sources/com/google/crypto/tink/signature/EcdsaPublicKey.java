package com.google.crypto.tink.signature;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.EllipticCurvesUtil;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import com.google.errorprone.annotations.Immutable;
import defpackage.jj1;
import defpackage.p5;
import java.security.spec.ECPoint;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
public final class EcdsaPublicKey extends SignaturePublicKey {
    public final EcdsaParameters a;
    public final ECPoint b;
    public final Bytes c;
    public final Integer d;

    public EcdsaPublicKey(EcdsaParameters ecdsaParameters, ECPoint eCPoint, Bytes bytes, Integer num) {
        this.a = ecdsaParameters;
        this.b = eCPoint;
        this.c = bytes;
        this.d = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof EcdsaPublicKey)) {
            return false;
        }
        EcdsaPublicKey ecdsaPublicKey = (EcdsaPublicKey) key;
        return ecdsaPublicKey.a.equals(this.a) && ecdsaPublicKey.b.equals(this.b) && Objects.equals(ecdsaPublicKey.d, this.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    public ECPoint getPublicPoint() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey, com.google.crypto.tink.Key
    public EcdsaParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public EcdsaParameters a;
        public ECPoint b;
        public Integer c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public EcdsaPublicKey build() {
            Bytes legacyOutputPrefix;
            EcdsaParameters ecdsaParameters = this.a;
            if (ecdsaParameters == null) {
                p5.j("Cannot build without parameters");
                return null;
            }
            ECPoint eCPoint = this.b;
            if (eCPoint == null) {
                p5.j("Cannot build without public point");
                return null;
            }
            EllipticCurvesUtil.checkPointOnCurve(eCPoint, ecdsaParameters.getCurveType().toParameterSpec().getCurve());
            if (this.a.hasIdRequirement() && this.c == null) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!this.a.hasIdRequirement() && this.c != null) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            if (this.a.getVariant() == EcdsaParameters.Variant.NO_PREFIX) {
                legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == EcdsaParameters.Variant.LEGACY || this.a.getVariant() == EcdsaParameters.Variant.CRUNCHY) {
                legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.c.intValue());
            } else {
                if (this.a.getVariant() != EcdsaParameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown EcdsaParameters.Variant: ");
                    return null;
                }
                legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.c.intValue());
            }
            return new EcdsaPublicKey(this.a, this.b, legacyOutputPrefix, this.c);
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.c = num;
            return this;
        }

        public Builder setParameters(EcdsaParameters ecdsaParameters) {
            this.a = ecdsaParameters;
            return this;
        }

        public Builder setPublicPoint(ECPoint eCPoint) {
            this.b = eCPoint;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
