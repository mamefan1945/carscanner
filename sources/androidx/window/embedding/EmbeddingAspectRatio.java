package androidx.window.embedding;

import defpackage.jj1;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmbeddingAspectRatio {
    public final String a;
    public final float b;
    public static final Companion Companion = new Companion(0);
    public static final EmbeddingAspectRatio ALWAYS_ALLOW = new EmbeddingAspectRatio("ALWAYS_ALLOW", qf.HUE_RED);
    public static final EmbeddingAspectRatio ALWAYS_DISALLOW = new EmbeddingAspectRatio("ALWAYS_DISALLOW", -1.0f);

    public EmbeddingAspectRatio(String str, float f) {
        this.a = str;
        this.b = f;
    }

    public static final EmbeddingAspectRatio ratio(float f) {
        return Companion.ratio(f);
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof EmbeddingAspectRatio)) {
            return false;
        }
        EmbeddingAspectRatio embeddingAspectRatio = (EmbeddingAspectRatio) obj;
        return this.b == embeddingAspectRatio.b && this.a.equals(embeddingAspectRatio.a);
    }

    public final int hashCode() {
        return (Float.floatToIntBits(this.b) * 31) + this.a.hashCode();
    }

    public final String toString() {
        return "EmbeddingAspectRatio(" + this.a + ')';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final EmbeddingAspectRatio a(float f) {
            EmbeddingAspectRatio embeddingAspectRatio = EmbeddingAspectRatio.ALWAYS_ALLOW;
            if (f == embeddingAspectRatio.b) {
                return embeddingAspectRatio;
            }
            EmbeddingAspectRatio embeddingAspectRatio2 = EmbeddingAspectRatio.ALWAYS_DISALLOW;
            return f == embeddingAspectRatio2.b ? embeddingAspectRatio2 : ratio(f);
        }

        public final EmbeddingAspectRatio ratio(float f) {
            if (f <= 1.0f) {
                jj1.h("Ratio must be greater than 1.");
                return null;
            }
            return new EmbeddingAspectRatio("ratio:" + f, f);
        }

        private Companion() {
        }
    }
}
