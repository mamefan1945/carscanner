package androidx.window.embedding;

import defpackage.im0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmbeddingConfiguration {
    public final DimAreaBehavior a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public DimAreaBehavior a = DimAreaBehavior.UNDEFINED;

        public final EmbeddingConfiguration build() {
            return new EmbeddingConfiguration(this.a);
        }

        public final Builder setDimAreaBehavior(DimAreaBehavior dimAreaBehavior) {
            dimAreaBehavior.getClass();
            this.a = dimAreaBehavior;
            return this;
        }
    }

    public EmbeddingConfiguration(DimAreaBehavior dimAreaBehavior) {
        this.a = dimAreaBehavior;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof EmbeddingConfiguration) {
            return im0.c(this.a, ((EmbeddingConfiguration) obj).a);
        }
        return false;
    }

    public final DimAreaBehavior getDimAreaBehavior() {
        return this.a;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "EmbeddingConfiguration{" + this.a + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class DimAreaBehavior {
        public final byte a;
        public static final Companion Companion = new Companion(0);
        public static final DimAreaBehavior UNDEFINED = new DimAreaBehavior(0);
        public static final DimAreaBehavior ON_ACTIVITY_STACK = new DimAreaBehavior(1);
        public static final DimAreaBehavior ON_TASK = new DimAreaBehavior(2);

        /* JADX WARN: Multi-variable type inference failed */
        public DimAreaBehavior(int i) {
            this.a = i;
        }

        public final String toString() {
            String str;
            byte b = this.a;
            if (b == 0) {
                str = "UNDEFINED";
            } else if (b != 1) {
                str = b != 2 ? "UNKNOWN" : "ON_TASK";
            } else {
                str = "ON_ACTIVITY_STACK";
            }
            return "DimAreaBehavior=".concat(str);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            private Companion() {
            }
        }
    }
}
