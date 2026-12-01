package androidx.window.embedding;

import android.graphics.Color;
import defpackage.jj1;
import defpackage.v30;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class EmbeddingAnimationBackground {
    public static final Companion Companion = new Companion(0);
    public static final EmbeddingAnimationBackground DEFAULT = new v30();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ColorBackground extends EmbeddingAnimationBackground {
        public final int a;

        public ColorBackground(int i) {
            super(0);
            this.a = i;
            if (Color.alpha(i) == 255) {
                return;
            }
            jj1.h("Background color must be opaque");
            throw null;
        }

        public final boolean equals(Object obj) {
            if (obj == this) {
                return true;
            }
            if (obj instanceof ColorBackground) {
                return this.a == ((ColorBackground) obj).a;
            }
            return false;
        }

        public final int getColor() {
            return this.a;
        }

        public final int hashCode() {
            return this.a;
        }

        public final String toString() {
            return "ColorBackground{color:" + Integer.toHexString(this.a) + '}';
        }
    }

    public /* synthetic */ EmbeddingAnimationBackground(int i) {
        this();
    }

    public static final ColorBackground createColorBackground(int i) {
        return Companion.createColorBackground(i);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final ColorBackground createColorBackground(int i) {
            return new ColorBackground(i);
        }

        private Companion() {
        }
    }

    private EmbeddingAnimationBackground() {
    }
}
