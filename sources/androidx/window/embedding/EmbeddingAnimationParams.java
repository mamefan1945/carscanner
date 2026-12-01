package androidx.window.embedding;

import defpackage.im0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmbeddingAnimationParams {
    public final EmbeddingAnimationBackground a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public EmbeddingAnimationBackground a = EmbeddingAnimationBackground.DEFAULT;

        public final EmbeddingAnimationParams build() {
            return new EmbeddingAnimationParams(this.a);
        }

        public final Builder setAnimationBackground(EmbeddingAnimationBackground embeddingAnimationBackground) {
            embeddingAnimationBackground.getClass();
            this.a = embeddingAnimationBackground;
            return this;
        }
    }

    public EmbeddingAnimationParams(EmbeddingAnimationBackground embeddingAnimationBackground) {
        this.a = embeddingAnimationBackground;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof EmbeddingAnimationParams)) {
            return false;
        }
        return im0.c(this.a, ((EmbeddingAnimationParams) obj).a);
    }

    public final EmbeddingAnimationBackground getAnimationBackground() {
        return this.a;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "EmbeddingAnimationParams:{animationBackground=" + this.a + " }";
    }
}
