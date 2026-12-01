package androidx.window.embedding;

import defpackage.im0;
import defpackage.qw;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OverlayAttributes {
    public final EmbeddingBounds a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public EmbeddingBounds a = EmbeddingBounds.BOUNDS_EXPANDED;

        public final OverlayAttributes build() {
            return new OverlayAttributes(this.a);
        }

        public final Builder setBounds(EmbeddingBounds embeddingBounds) {
            embeddingBounds.getClass();
            this.a = embeddingBounds;
            return this;
        }
    }

    public /* synthetic */ OverlayAttributes(EmbeddingBounds embeddingBounds, int i, qw qwVar) {
        this((i & 1) != 0 ? EmbeddingBounds.BOUNDS_EXPANDED : embeddingBounds);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof OverlayAttributes)) {
            return false;
        }
        return im0.c(this.a, ((OverlayAttributes) obj).a);
    }

    public final EmbeddingBounds getBounds() {
        return this.a;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "OverlayAttributes: {bounds=" + this.a + '}';
    }

    public OverlayAttributes(EmbeddingBounds embeddingBounds) {
        embeddingBounds.getClass();
        this.a = embeddingBounds;
    }

    public OverlayAttributes() {
        this(null, 1, 0 == true ? 1 : 0);
    }
}
