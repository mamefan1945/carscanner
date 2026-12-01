package com.google.crypto.tink.aead;

import com.google.errorprone.annotations.Immutable;
import defpackage.b2;
import defpackage.p5;
import java.security.GeneralSecurityException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class XAesGcmParameters extends AeadParameters {
    public final Variant a;
    public final int b;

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

    public XAesGcmParameters(Variant variant, int i) {
        this.a = variant;
        this.b = i;
    }

    public static XAesGcmParameters create(Variant variant, int i) throws GeneralSecurityException {
        if (i >= 8 && i <= 12) {
            return new XAesGcmParameters(variant, i);
        }
        p5.j("Salt size must be between 8 and 12 bytes");
        return null;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof XAesGcmParameters)) {
            return false;
        }
        XAesGcmParameters xAesGcmParameters = (XAesGcmParameters) obj;
        return xAesGcmParameters.getVariant() == getVariant() && xAesGcmParameters.getSaltSizeBytes() == getSaltSizeBytes();
    }

    public int getSaltSizeBytes() {
        return this.b;
    }

    public Variant getVariant() {
        return this.a;
    }

    @Override // com.google.crypto.tink.Parameters
    public boolean hasIdRequirement() {
        return this.a != Variant.NO_PREFIX;
    }

    public final int hashCode() {
        return Objects.hash(XAesGcmParameters.class, this.a, Integer.valueOf(this.b));
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("X-AES-GCM Parameters (variant: ");
        sb.append(this.a);
        sb.append("salt_size_bytes: ");
        return b2.r(sb, ")", this.b);
    }
}
