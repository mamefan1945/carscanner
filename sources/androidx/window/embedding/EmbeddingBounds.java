package androidx.window.embedding;

import androidx.window.layout.DisplayFeature;
import androidx.window.layout.FoldingFeature;
import androidx.window.layout.WindowLayoutInfo;
import defpackage.b2;
import defpackage.im0;
import defpackage.jj1;
import defpackage.ug;
import defpackage.vo;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EmbeddingBounds {
    public static final EmbeddingBounds BOUNDS_EXPANDED;
    public static final EmbeddingBounds BOUNDS_HINGE_BOTTOM;
    public static final EmbeddingBounds BOUNDS_HINGE_LEFT;
    public static final EmbeddingBounds BOUNDS_HINGE_RIGHT;
    public static final EmbeddingBounds BOUNDS_HINGE_TOP;
    public static final Companion Companion = new Companion(0);
    public final Alignment a;
    public final Dimension b;
    public final Dimension c;

    static {
        Alignment alignment = Alignment.ALIGN_TOP;
        Dimension dimension = Dimension.DIMENSION_EXPANDED;
        BOUNDS_EXPANDED = new EmbeddingBounds(alignment, dimension, dimension);
        Dimension dimension2 = Dimension.DIMENSION_HINGE;
        BOUNDS_HINGE_TOP = new EmbeddingBounds(alignment, dimension, dimension2);
        BOUNDS_HINGE_LEFT = new EmbeddingBounds(Alignment.ALIGN_LEFT, dimension2, dimension);
        BOUNDS_HINGE_BOTTOM = new EmbeddingBounds(Alignment.ALIGN_BOTTOM, dimension, dimension2);
        BOUNDS_HINGE_RIGHT = new EmbeddingBounds(Alignment.ALIGN_RIGHT, dimension2, dimension);
    }

    public EmbeddingBounds(Alignment alignment, Dimension dimension, Dimension dimension2) {
        alignment.getClass();
        dimension.getClass();
        dimension2.getClass();
        this.a = alignment;
        this.b = dimension;
        this.c = dimension2;
    }

    public static FoldingFeature a(WindowLayoutInfo windowLayoutInfo) {
        List<DisplayFeature> displayFeatures = windowLayoutInfo.getDisplayFeatures();
        ArrayList arrayList = new ArrayList();
        for (Object obj : displayFeatures) {
            if (obj instanceof FoldingFeature) {
                arrayList.add(obj);
            }
        }
        if (arrayList.size() == 1) {
            return (FoldingFeature) arrayList.get(0);
        }
        return null;
    }

    public final boolean b(WindowLayoutInfo windowLayoutInfo) {
        if (this.c.equals(Dimension.DIMENSION_HINGE)) {
            FoldingFeature foldingFeatureA = a(windowLayoutInfo);
            if (!(foldingFeatureA == null ? false : im0.c(foldingFeatureA.b(), FoldingFeature.Orientation.HORIZONTAL)) || vo.i(Alignment.ALIGN_LEFT, Alignment.ALIGN_RIGHT).contains(this.a)) {
                return true;
            }
        }
        return false;
    }

    public final boolean c(WindowLayoutInfo windowLayoutInfo) {
        if (this.b.equals(Dimension.DIMENSION_HINGE)) {
            FoldingFeature foldingFeatureA = a(windowLayoutInfo);
            if (!(foldingFeatureA == null ? false : im0.c(foldingFeatureA.b(), FoldingFeature.Orientation.VERTICAL)) || vo.i(Alignment.ALIGN_TOP, Alignment.ALIGN_BOTTOM).contains(this.a)) {
                return true;
            }
        }
        return false;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof EmbeddingBounds)) {
            return false;
        }
        EmbeddingBounds embeddingBounds = (EmbeddingBounds) obj;
        return this.a.equals(embeddingBounds.a) && this.b.equals(embeddingBounds.b) && this.c.equals(embeddingBounds.c);
    }

    public final Alignment getAlignment() {
        return this.a;
    }

    public final Dimension getHeight() {
        return this.c;
    }

    public final Dimension getWidth() {
        return this.b;
    }

    public final int hashCode() {
        return this.c.a.hashCode() + ((this.b.a.hashCode() + (this.a.a * 31)) * 31);
    }

    public final String toString() {
        return "Bounds:{alignment=" + this.a + ", width=" + this.b + ", height=" + this.c + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Alignment {
        public final byte a;
        public static final Companion Companion = new Companion(0);
        public static final Alignment ALIGN_LEFT = new Alignment(0);
        public static final Alignment ALIGN_TOP = new Alignment(1);
        public static final Alignment ALIGN_RIGHT = new Alignment(2);
        public static final Alignment ALIGN_BOTTOM = new Alignment(3);

        /* JADX WARN: Multi-variable type inference failed */
        public Alignment(int i) {
            this.a = i;
            if (i < 0 || i >= 4) {
                jj1.h("Failed requirement.");
                throw null;
            }
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (obj instanceof Alignment) {
                return this.a == ((Alignment) obj).a;
            }
            return false;
        }

        public final int hashCode() {
            return this.a;
        }

        public final String toString() {
            byte b = this.a;
            if (b == 0) {
                return "left";
            }
            if (b == 1) {
                return "top";
            }
            if (b != 2) {
                return b != 3 ? b2.j(b, "unknown position:") : "bottom";
            }
            return "right";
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

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class Dimension {
        public static final Companion Companion = new Companion(0);
        public static final Dimension DIMENSION_EXPANDED = new j(1.0f);
        public static final Dimension DIMENSION_HINGE = new h("hinge");
        public final String a;

        public Dimension(String str) {
            this.a = str;
        }

        public static final Dimension pixel(int i) {
            return Companion.pixel(i);
        }

        public static final Dimension ratio(float f) {
            return Companion.ratio(f);
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof Dimension)) {
                return false;
            }
            return this.a.equals(((Dimension) obj).a);
        }

        public final int hashCode() {
            return this.a.hashCode();
        }

        public final String toString() {
            return this.a;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public final Dimension pixel(int i) {
                return new i(i);
            }

            public final Dimension ratio(float f) {
                return new j(f);
            }

            private Companion() {
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public static ug a(ug ugVar, int i, int i2) {
            return new ug(ugVar.a + i, ugVar.b + i2, ugVar.c + i, ugVar.d + i2);
        }

        private Companion() {
        }
    }
}
