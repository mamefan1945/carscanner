package com.google.crypto.tink.signature;

import com.google.crypto.tink.Key;
import com.google.crypto.tink.internal.OutputPrefixUtil;
import com.google.crypto.tink.util.Bytes;
import defpackage.b2;
import defpackage.jj1;
import defpackage.p5;
import java.math.BigInteger;
import java.security.GeneralSecurityException;
import java.util.Objects;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RsaSsaPssPublicKey extends SignaturePublicKey {
    public final RsaSsaPssParameters a;
    public final BigInteger b;
    public final Bytes c;
    public final Integer d;

    public RsaSsaPssPublicKey(RsaSsaPssParameters rsaSsaPssParameters, BigInteger bigInteger, Bytes bytes, Integer num) {
        this.a = rsaSsaPssParameters;
        this.b = bigInteger;
        this.c = bytes;
        this.d = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof RsaSsaPssPublicKey)) {
            return false;
        }
        RsaSsaPssPublicKey rsaSsaPssPublicKey = (RsaSsaPssPublicKey) key;
        return rsaSsaPssPublicKey.a.equals(this.a) && rsaSsaPssPublicKey.b.equals(this.b) && Objects.equals(rsaSsaPssPublicKey.d, this.d);
    }

    @Override // com.google.crypto.tink.Key
    @Nullable
    public Integer getIdRequirementOrNull() {
        return this.d;
    }

    public BigInteger getModulus() {
        return this.b;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey
    public Bytes getOutputPrefix() {
        return this.c;
    }

    @Override // com.google.crypto.tink.signature.SignaturePublicKey, com.google.crypto.tink.Key
    public RsaSsaPssParameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public RsaSsaPssParameters a;
        public BigInteger b;
        public Integer c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public RsaSsaPssPublicKey build() {
            Bytes legacyOutputPrefix;
            if (this.a == null) {
                p5.j("Cannot build without parameters");
                return null;
            }
            BigInteger bigInteger = this.b;
            if (bigInteger == null) {
                p5.j("Cannot build without modulus");
                return null;
            }
            int iBitLength = bigInteger.bitLength();
            int modulusSizeBits = this.a.getModulusSizeBits();
            if (iBitLength != modulusSizeBits) {
                throw new GeneralSecurityException(b2.l(iBitLength, "Got modulus size ", ", but parameters requires modulus size ", modulusSizeBits));
            }
            if (this.a.hasIdRequirement() && this.c == null) {
                p5.j("Cannot create key without ID requirement with parameters with ID requirement");
                return null;
            }
            if (!this.a.hasIdRequirement() && this.c != null) {
                p5.j("Cannot create key with ID requirement with parameters without ID requirement");
                return null;
            }
            if (this.a.getVariant() == RsaSsaPssParameters.Variant.NO_PREFIX) {
                legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == RsaSsaPssParameters.Variant.LEGACY || this.a.getVariant() == RsaSsaPssParameters.Variant.CRUNCHY) {
                legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.c.intValue());
            } else {
                if (this.a.getVariant() != RsaSsaPssParameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown RsaSsaPssParameters.Variant: ");
                    return null;
                }
                legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.c.intValue());
            }
            return new RsaSsaPssPublicKey(this.a, this.b, legacyOutputPrefix, this.c);
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.c = num;
            return this;
        }

        public Builder setModulus(BigInteger bigInteger) {
            this.b = bigInteger;
            return this;
        }

        public Builder setParameters(RsaSsaPssParameters rsaSsaPssParameters) {
            this.a = rsaSsaPssParameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
