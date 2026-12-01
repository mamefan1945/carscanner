package com.google.crypto.tink.aead;

import com.google.errorprone.annotations.Immutable;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LegacyKmsAeadParameters extends AeadParameters {
    public final String a;
    public final Variant b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Immutable
    public static final class Variant {
        public final String a;
        public static final Variant TINK = new Variant("TINK");
        public static final Variant NO_PREFIX = new Variant("NO_PREFIX");

        public Variant(String str) {
            this.a = str;
        }

        public final String toString() {
            return this.a;
        }
    }

    public LegacyKmsAeadParameters(String str, Variant variant) {
        this.a = str;
        this.b = variant;
    }

    public static LegacyKmsAeadParameters create(String str) {
        return new LegacyKmsAeadParameters(str, Variant.NO_PREFIX);
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof LegacyKmsAeadParameters)) {
            return false;
        }
        LegacyKmsAeadParameters legacyKmsAeadParameters = (LegacyKmsAeadParameters) obj;
        return legacyKmsAeadParameters.a.equals(this.a) && legacyKmsAeadParameters.b.equals(this.b);
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.b != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(LegacyKmsAeadParameters.class, this.a, this.b);
    }

    public String keyUri() {
        return this.a;
    }

    public final String toString() {
        return "LegacyKmsAead Parameters (keyUri: " + this.a + ", variant: " + this.b + ")";
    }

    public Variant variant() {
        return this.b;
    }

    public static LegacyKmsAeadParameters create(String str, Variant variant) {
        return new LegacyKmsAeadParameters(str, variant);
    }
}
