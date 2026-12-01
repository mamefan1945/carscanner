package com.google.crypto.tink.signature;

import com.google.errorprone.annotations.Immutable;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Ed25519Parameters extends SignatureParameters {
    public final Variant a;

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

    public Ed25519Parameters(Variant variant) {
        this.a = variant;
    }

    public static Ed25519Parameters create() {
        return new Ed25519Parameters(Variant.NO_PREFIX);
    }

    public final boolean equals(Object obj) {
        return (obj instanceof Ed25519Parameters) && ((Ed25519Parameters) obj).getVariant() == getVariant();
    }

    public Variant getVariant() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.a != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(Ed25519Parameters.class, this.a);
    }

    public final String toString() {
        return "Ed25519 Parameters (variant: " + this.a + ")";
    }

    public static Ed25519Parameters create(Variant variant) {
        return new Ed25519Parameters(variant);
    }
}
