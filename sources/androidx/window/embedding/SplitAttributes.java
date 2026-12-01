package androidx.window.embedding;

import defpackage.ax1;
import defpackage.b2;
import defpackage.im0;
import defpackage.jj1;
import defpackage.pa2;
import defpackage.qf;
import defpackage.zw1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitAttributes {
    public static final Companion Companion = new Companion(0);
    public static final String e = "SplitAttributes";
    public final SplitType a;
    public final LayoutDirection b;
    public final EmbeddingAnimationParams c;
    public final DividerAttributes d;

    public SplitAttributes(SplitType splitType, LayoutDirection layoutDirection, EmbeddingAnimationParams embeddingAnimationParams, DividerAttributes dividerAttributes) {
        this.a = splitType;
        this.b = layoutDirection;
        this.c = embeddingAnimationParams;
        this.d = dividerAttributes;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SplitAttributes)) {
            return false;
        }
        SplitAttributes splitAttributes = (SplitAttributes) obj;
        return im0.c(this.a, splitAttributes.a) && im0.c(this.b, splitAttributes.b) && im0.c(this.c, splitAttributes.c) && im0.c(this.d, splitAttributes.d);
    }

    public final EmbeddingAnimationParams getAnimationParams() {
        return this.c;
    }

    public final DividerAttributes getDividerAttributes() {
        return this.d;
    }

    public final LayoutDirection getLayoutDirection() {
        return this.b;
    }

    public final SplitType getSplitType() {
        return this.a;
    }

    public final int hashCode() {
        return this.d.hashCode() + ((this.c.a.hashCode() + ((this.b.hashCode() + (this.a.hashCode() * 31)) * 31)) * 31);
    }

    public final String toString() {
        return "SplitAttributes:{splitType=" + this.a + ", layoutDir=" + this.b + ", animationParams=" + this.c + ", dividerAttributes=" + this.d + " }";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class LayoutDirection {
        public final String a;
        public final byte b;
        public static final Companion Companion = new Companion(0);
        public static final LayoutDirection LOCALE = new LayoutDirection("LOCALE", 0);
        public static final LayoutDirection LEFT_TO_RIGHT = new LayoutDirection("LEFT_TO_RIGHT", 1);
        public static final LayoutDirection RIGHT_TO_LEFT = new LayoutDirection("RIGHT_TO_LEFT", 2);
        public static final LayoutDirection TOP_TO_BOTTOM = new LayoutDirection("TOP_TO_BOTTOM", 3);
        public static final LayoutDirection BOTTOM_TO_TOP = new LayoutDirection("BOTTOM_TO_TOP", 4);

        /* JADX WARN: Multi-variable type inference failed */
        public LayoutDirection(String str, int i) {
            this.a = str;
            this.b = i;
        }

        public final String toString() {
            return this.a;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public static LayoutDirection a(int i) {
                LayoutDirection layoutDirection = LayoutDirection.LEFT_TO_RIGHT;
                if (i == layoutDirection.b) {
                    return layoutDirection;
                }
                LayoutDirection layoutDirection2 = LayoutDirection.RIGHT_TO_LEFT;
                if (i == layoutDirection2.b) {
                    return layoutDirection2;
                }
                LayoutDirection layoutDirection3 = LayoutDirection.LOCALE;
                if (i == layoutDirection3.b) {
                    return layoutDirection3;
                }
                LayoutDirection layoutDirection4 = LayoutDirection.TOP_TO_BOTTOM;
                if (i == layoutDirection4.b) {
                    return layoutDirection4;
                }
                LayoutDirection layoutDirection5 = LayoutDirection.BOTTOM_TO_TOP;
                if (i == layoutDirection5.b) {
                    return layoutDirection5;
                }
                jj1.h(b2.j(i, "Undefined value:"));
                return null;
            }

            private Companion() {
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class SplitType {
        public static final Companion Companion;
        public static final SplitType SPLIT_TYPE_EQUAL;
        public static final SplitType SPLIT_TYPE_EXPAND;
        public static final SplitType SPLIT_TYPE_HINGE;
        public final String a;
        public final float b;

        static {
            Companion companion = new Companion(0);
            Companion = companion;
            SPLIT_TYPE_EXPAND = new SplitType("expandContainers", qf.HUE_RED);
            SPLIT_TYPE_EQUAL = companion.ratio(0.5f);
            SPLIT_TYPE_HINGE = new SplitType("hinge", -1.0f);
        }

        public SplitType(String str, float f) {
            this.a = str;
            this.b = f;
        }

        public static final SplitType ratio(float f) {
            return Companion.ratio(f);
        }

        public final boolean equals(Object obj) {
            if (obj == this) {
                return true;
            }
            if (!(obj instanceof SplitType)) {
                return false;
            }
            SplitType splitType = (SplitType) obj;
            return this.b == splitType.b && this.a.equals(splitType.a);
        }

        public final int hashCode() {
            return (Float.floatToIntBits(this.b) * 31) + this.a.hashCode();
        }

        public final String toString() {
            return this.a;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            public final SplitType ratio(float f) {
                zw1 zw1Var = ax1.Companion;
                Float fValueOf = Float.valueOf(f);
                String str = SplitAttributes.e;
                str.getClass();
                Object objA = zw1.a(zw1Var, fValueOf, str, pa2.STRICT).b("Ratio must be in range (0.0, 1.0). Use SplitType.expandContainers() instead of 0 or 1.", new q(f)).a();
                objA.getClass();
                float fFloatValue = ((Number) objA).floatValue();
                return new SplitType("ratio:" + fFloatValue, fFloatValue);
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

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public SplitType a;
        public LayoutDirection b;
        public EmbeddingAnimationParams c;
        public DividerAttributes d;

        /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
        public Builder(SplitAttributes splitAttributes) {
            this();
            splitAttributes.getClass();
            setSplitType(splitAttributes.getSplitType()).setLayoutDirection(splitAttributes.getLayoutDirection()).setAnimationParams(this.c).setDividerAttributes(splitAttributes.getDividerAttributes());
        }

        public final SplitAttributes build() {
            return new SplitAttributes(this.a, this.b, this.c, this.d);
        }

        public final Builder setAnimationParams(EmbeddingAnimationParams embeddingAnimationParams) {
            embeddingAnimationParams.getClass();
            this.c = embeddingAnimationParams;
            return this;
        }

        public final Builder setDividerAttributes(DividerAttributes dividerAttributes) {
            dividerAttributes.getClass();
            this.d = dividerAttributes;
            return this;
        }

        public final Builder setLayoutDirection(LayoutDirection layoutDirection) {
            layoutDirection.getClass();
            this.b = layoutDirection;
            return this;
        }

        public final Builder setSplitType(SplitType splitType) {
            splitType.getClass();
            this.a = splitType;
            return this;
        }

        public Builder() {
            this.a = SplitType.SPLIT_TYPE_EQUAL;
            this.b = LayoutDirection.LOCALE;
            this.c = new EmbeddingAnimationParams.Builder().build();
            this.d = DividerAttributes.NO_DIVIDER;
        }
    }
}
