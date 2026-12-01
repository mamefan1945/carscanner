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
public final class RsaSsaPkcs1PublicKey extends SignaturePublicKey {
    public final RsaSsaPkcs1Parameters a;
    public final BigInteger b;
    public final Bytes c;
    public final Integer d;

    public RsaSsaPkcs1PublicKey(RsaSsaPkcs1Parameters rsaSsaPkcs1Parameters, BigInteger bigInteger, Bytes bytes, Integer num) {
        this.a = rsaSsaPkcs1Parameters;
        this.b = bigInteger;
        this.c = bytes;
        this.d = num;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    @Override // com.google.crypto.tink.Key
    public boolean equalsKey(Key key) {
        if (!(key instanceof RsaSsaPkcs1PublicKey)) {
            return false;
        }
        RsaSsaPkcs1PublicKey rsaSsaPkcs1PublicKey = (RsaSsaPkcs1PublicKey) key;
        return rsaSsaPkcs1PublicKey.a.equals(this.a) && rsaSsaPkcs1PublicKey.b.equals(this.b) && Objects.equals(rsaSsaPkcs1PublicKey.d, this.d);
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
    public RsaSsaPkcs1Parameters getParameters() {
        return this.a;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public RsaSsaPkcs1Parameters a;
        public BigInteger b;
        public Integer c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
        }

        public RsaSsaPkcs1PublicKey build() {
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
            if (this.a.getVariant() == RsaSsaPkcs1Parameters.Variant.NO_PREFIX) {
                legacyOutputPrefix = OutputPrefixUtil.EMPTY_PREFIX;
            } else if (this.a.getVariant() == RsaSsaPkcs1Parameters.Variant.LEGACY || this.a.getVariant() == RsaSsaPkcs1Parameters.Variant.CRUNCHY) {
                legacyOutputPrefix = OutputPrefixUtil.getLegacyOutputPrefix(this.c.intValue());
            } else {
                if (this.a.getVariant() != RsaSsaPkcs1Parameters.Variant.TINK) {
                    jj1.c(this.a.getVariant(), "Unknown RsaSsaPkcs1Parameters.Variant: ");
                    return null;
                }
                legacyOutputPrefix = OutputPrefixUtil.getTinkOutputPrefix(this.c.intValue());
            }
            return new RsaSsaPkcs1PublicKey(this.a, this.b, legacyOutputPrefix, this.c);
        }

        public Builder setIdRequirement(@Nullable Integer num) {
            this.c = num;
            return this;
        }

        public Builder setModulus(BigInteger bigInteger) {
            this.b = bigInteger;
            return this;
        }

        public Builder setParameters(RsaSsaPkcs1Parameters rsaSsaPkcs1Parameters) {
            this.a = rsaSsaPkcs1Parameters;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
