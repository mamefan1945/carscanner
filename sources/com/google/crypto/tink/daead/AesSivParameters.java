package com.google.crypto.tink.daead;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.security.InvalidAlgorithmParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AesSivParameters extends DeterministicAeadParameters {
    public final int a;
    public final Variant b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Variant {
        public final String a;
        public static final Variant TINK = new Variant("TINK");
        public static final Variant CRUNCHY = new Variant("CRUNCHY");
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public AesSivParameters(int i, Variant variant) {
        this.a = i;
        this.b = variant;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof AesSivParameters)) {
            return false;
        }
        AesSivParameters aesSivParameters = (AesSivParameters) obj;
        return aesSivParameters.getKeySizeBytes() == getKeySizeBytes() && aesSivParameters.getVariant() == getVariant();
    }

    public int getKeySizeBytes() {
        return this.a;
    }

    public Variant getVariant() {
        return this.b;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.b != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(AesSivParameters.class, Integer.valueOf(this.a), this.b);
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("AesSiv Parameters (variant: ");
        sb.append(this.b);
        sb.append(", ");
        return b2.r(sb, "-byte key)", this.a);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public Integer a;
        public Variant b;

        private Builder() {
            this.a = null;
            this.b = Variant.NO_PREFIX;
        }

        public AesSivParameters build() {
            Integer num = this.a;
            if (num == null) {
                p5.j("Key size is not set");
                return null;
            }
            if (this.b != null) {
                return new AesSivParameters(num.intValue(), this.b);
            }
            p5.j("Variant is not set");
            return null;
        }

        public Builder setKeySizeBytes(int i) throws InvalidAlgorithmParameterException {
            if (i != 32 && i != 48 && i != 64) {
                throw new InvalidAlgorithmParameterException(String.format("Invalid key size %d; only 32-byte, 48-byte and 64-byte AES-SIV keys are supported", Integer.valueOf(i)));
            }
            this.a = Integer.valueOf(i);
            return this;
        }

        public Builder setVariant(Variant variant) {
            this.b = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
