package com.google.crypto.tink.hybrid;

import com.google.errorprone.annotations.Immutable;
import defpackage.aj0;
import defpackage.p5;
import defpackage.xi0;
import defpackage.zi0;
import java.security.GeneralSecurityException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HpkeParameters extends HybridParameters {
    public final aj0 a;
    public final zi0 b;
    public final xi0 c;
    public final Variant d;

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

    public HpkeParameters(aj0 aj0Var, zi0 zi0Var, xi0 xi0Var, Variant variant) {
        this.a = aj0Var;
        this.b = zi0Var;
        this.c = xi0Var;
        this.d = variant;
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof HpkeParameters)) {
            return false;
        }
        HpkeParameters hpkeParameters = (HpkeParameters) obj;
        return this.a == hpkeParameters.a && this.b == hpkeParameters.b && this.c == hpkeParameters.c && this.d == hpkeParameters.d;
    }

    public Variant getVariant() {
        return this.d;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.d != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(HpkeParameters.class, this.a, this.b, this.c, this.d);
    }

    public final String toString() {
        return "HPKE Parameters (Variant: " + this.d + ", KemId: " + this.a + ", KdfId: " + this.b + ", AeadId: " + this.c + ")";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public aj0 a;
        public zi0 b;
        public xi0 c;
        public Variant d;

        private Builder() {
            this.a = null;
            this.b = null;
            this.c = null;
            this.d = Variant.NO_PREFIX;
        }

        public HpkeParameters build() throws GeneralSecurityException {
            aj0 aj0Var = this.a;
            if (aj0Var == null) {
                p5.j("HPKE KEM parameter is not set");
                return null;
            }
            zi0 zi0Var = this.b;
            if (zi0Var == null) {
                p5.j("HPKE KDF parameter is not set");
                return null;
            }
            xi0 xi0Var = this.c;
            if (xi0Var == null) {
                p5.j("HPKE AEAD parameter is not set");
                return null;
            }
            Variant variant = this.d;
            if (variant != null) {
                return new HpkeParameters(aj0Var, zi0Var, xi0Var, variant);
            }
            p5.j("HPKE variant is not set");
            return null;
        }

        public Builder setVariant(Variant variant) {
            this.d = variant;
            return this;
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
