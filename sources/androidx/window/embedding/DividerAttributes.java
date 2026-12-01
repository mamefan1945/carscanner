package androidx.window.embedding;

import defpackage.b2;
import defpackage.g00;
import defpackage.im0;
import defpackage.jj1;
import defpackage.p5;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class DividerAttributes {
    public static final int COLOR_SYSTEM_DEFAULT = -16777216;
    public static final float DRAG_RANGE_VALUE_UNSPECIFIED = -1.0f;
    public static final int TYPE_VALUE_DRAGGABLE = 1;
    public static final int TYPE_VALUE_FIXED = 0;
    public static final int WIDTH_SYSTEM_DEFAULT = -1;
    public final int a;
    public final int b;
    public static final Companion Companion = new Companion(0);
    public static final DividerAttributes NO_DIVIDER = new g00(-1, -16777216);

    public DividerAttributes(int i, int i2) {
        this.a = i;
        this.b = i2;
    }

    public final int getColor() {
        return this.b;
    }

    public final int getWidthDp() {
        return this.a;
    }

    public String toString() {
        return "DividerAttributes{width=" + this.a + ", color=" + this.b + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class DragRange {
        public static final Companion Companion = new Companion(0);
        public static final DragRange DRAG_RANGE_SYSTEM_DEFAULT = new b();

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class SplitRatioDragRange extends DragRange {
            public final float a;
            public final float b;

            public SplitRatioDragRange(float f, float f2) {
                super(0);
                this.a = f;
                this.b = f2;
                double d = f;
                if (d <= 0.0d || d >= 1.0d) {
                    jj1.h("minRatio must be in the interval (0.0, 1.0)");
                    throw null;
                }
                double d2 = f2;
                if (d2 <= 0.0d || d2 >= 1.0d) {
                    jj1.h("maxRatio must be in the interval (0.0, 1.0)");
                    throw null;
                }
                if (f <= f2) {
                    return;
                }
                jj1.h("minRatio must be less than or equal to maxRatio");
                throw null;
            }

            public final boolean equals(Object obj) {
                if (this == obj) {
                    return true;
                }
                if (!(obj instanceof SplitRatioDragRange)) {
                    return false;
                }
                SplitRatioDragRange splitRatioDragRange = (SplitRatioDragRange) obj;
                return this.a == splitRatioDragRange.a && this.b == splitRatioDragRange.b;
            }

            public final float getMaxRatio() {
                return this.b;
            }

            public final float getMinRatio() {
                return this.a;
            }

            public final int hashCode() {
                return Float.floatToIntBits(this.b) + (Float.floatToIntBits(this.a) * 31);
            }

            public final String toString() {
                return "SplitRatioDragRange[" + this.a + ", " + this.b + ']';
            }
        }

        public /* synthetic */ DragRange(int i) {
            this();
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            private Companion() {
            }
        }

        private DragRange() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public static void a(int i) {
            if ((i >>> 24) == 255) {
                return;
            }
            throw new IllegalArgumentException(("Divider color must be opaque. Got: " + Integer.toHexString(i)).toString());
        }

        public static void b(int i) {
            if (i == -1 || i >= 0) {
                return;
            }
            p5.i(b2.j(i, "widthDp must be greater than or equal to 0 or WIDTH_SYSTEM_DEFAULT. Got: "));
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class FixedDividerAttributes extends DividerAttributes {
        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof FixedDividerAttributes)) {
                return false;
            }
            FixedDividerAttributes fixedDividerAttributes = (FixedDividerAttributes) obj;
            return getWidthDp() == fixedDividerAttributes.getWidthDp() && getColor() == fixedDividerAttributes.getColor();
        }

        public final int hashCode() {
            return getColor() + (getWidthDp() * 31);
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder {
            public int a;
            public int b;

            /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
            public Builder(FixedDividerAttributes fixedDividerAttributes) {
                this();
                fixedDividerAttributes.getClass();
                this.a = fixedDividerAttributes.getWidthDp();
                this.b = fixedDividerAttributes.getColor();
            }

            public final FixedDividerAttributes build() {
                return new FixedDividerAttributes(this.a, this.b);
            }

            public final Builder setColor(int i) {
                DividerAttributes.Companion.getClass();
                Companion.a(i);
                this.b = i;
                return this;
            }

            public final Builder setWidthDp(int i) {
                DividerAttributes.Companion.getClass();
                Companion.b(i);
                this.a = i;
                return this;
            }

            public Builder() {
                this.a = -1;
                this.b = -16777216;
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class DraggableDividerAttributes extends DividerAttributes {
        public final DragRange c;

        public DraggableDividerAttributes(int i, int i2, DragRange dragRange) {
            super(i, i2);
            this.c = dragRange;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof DraggableDividerAttributes)) {
                return false;
            }
            DraggableDividerAttributes draggableDividerAttributes = (DraggableDividerAttributes) obj;
            return getWidthDp() == draggableDividerAttributes.getWidthDp() && getColor() == draggableDividerAttributes.getColor() && im0.c(this.c, draggableDividerAttributes.c);
        }

        public final DragRange getDragRange() {
            return this.c;
        }

        public final int hashCode() {
            return this.c.hashCode() + ((getColor() + (getWidthDp() * 31)) * 31);
        }

        @Override // androidx.window.embedding.DividerAttributes
        public final String toString() {
            return "DividerAttributes{width=" + getWidthDp() + ", color=" + getColor() + ", primaryContainerDragRange=" + this.c + '}';
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Builder {
            public int a;
            public int b;
            public DragRange c;

            /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
            public Builder(DraggableDividerAttributes draggableDividerAttributes) {
                this();
                draggableDividerAttributes.getClass();
                this.a = draggableDividerAttributes.getWidthDp();
                this.c = draggableDividerAttributes.getDragRange();
                this.b = draggableDividerAttributes.getColor();
            }

            public final DraggableDividerAttributes build() {
                return new DraggableDividerAttributes(this.a, this.b, this.c);
            }

            public final Builder setColor(int i) {
                DividerAttributes.Companion.getClass();
                Companion.a(i);
                this.b = i;
                return this;
            }

            public final Builder setDragRange(DragRange dragRange) {
                dragRange.getClass();
                this.c = dragRange;
                return this;
            }

            public final Builder setWidthDp(int i) {
                DividerAttributes.Companion.getClass();
                Companion.b(i);
                this.a = i;
                return this;
            }

            public Builder() {
                this.a = -1;
                this.b = -16777216;
                this.c = DragRange.DRAG_RANGE_SYSTEM_DEFAULT;
            }
        }
    }
}
