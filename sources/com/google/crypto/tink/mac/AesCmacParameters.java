package com.google.crypto.tink.mac;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.my1;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesCmacParameters extends MacParameters {
    public final int a;
    public final int b;
    public final Variant c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Variant {
        public final String a;
        public static final Variant TINK = new Variant("TINK");
        public static final Variant CRUNCHY = new Variant("CRUNCHY");
        public static final Variant LEGACY = new Variant("LEGACY");
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public AesCmacParameters(int i, int i2, Variant variant) {
        this.a = i;
        this.b = i2;
        this.c = variant;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AesCmacParameters)) {
            return false;
        }
        AesCmacParameters aesCmacParameters = (AesCmacParameters) obj;
        return aesCmacParameters.getKeySizeBytes() == getKeySizeBytes() && aesCmacParameters.getTotalTagSizeBytes() == getTotalTagSizeBytes() && aesCmacParameters.getVariant() == getVariant();
    }

    public int getCryptographicTagSizeBytes() {
        return this.b;
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    public int getTotalTagSizeBytes() {
        Variant variant = Variant.NO_PREFIX;
        Variant variant2 = this.c;
        if (variant2 == variant) {
            return getCryptographicTagSizeBytes();
        }
        if (variant2 == Variant.TINK) {
            return getCryptographicTagSizeBytes() + 5;
        }
        if (variant2 == Variant.CRUNCHY) {
            return getCryptographicTagSizeBytes() + 5;
        }
        if (variant2 == Variant.LEGACY) {
            return getCryptographicTagSizeBytes() + 5;
        }
        my1.k("Unknown variant");
        return 0;
    }

    public Variant getVariant() {
        return this.c;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.c != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(AesCmacParameters.class, Integer.valueOf(this.a), Integer.valueOf(this.b), this.c);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("AES-CMAC Parameters (variant: ");
        sb.append(this.c);
        sb.append(", ");
        sb.append(this.b);
        sb.append("-byte tags, and ");
        return b2.r(sb, "-byte key)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public Integer b;
        public Variant c;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = Variant.NO_PREFIX;
        }

        public AesCmacParameters build() throws GeneralSecurityException {
            Integer num = this.a;
            if (num == null) {
                p5.j("key size not set");
                return null;
            }
            if (this.b == null) {
                p5.j("tag size not set");
                return null;
            }
            if (this.c != null) {
                return new AesCmacParameters(num.intValue(), this.b.intValue(), this.c);
            }
            p5.j("variant not set");
            return null;
        }

        public Builder setKeySizeBytes(int i) throws InvalidAlgorithmParameterException {
            if (i != 16 && i != 32) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size %d; only 128-bit and 256-bit AES keys are supported", Integer.valueOf(i * 8)));
            }
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setTagSizeBytes(int i) throws GeneralSecurityException {
            if (i < 10 || 16 < i) {
                throw new GeneralSecurityException(b2.j(i, "Invalid tag size for AesCmacParameters: "));
            }
            this.b = Integer.valueOf(i);
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.c = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
